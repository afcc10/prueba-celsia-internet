import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { ClienteService } from '../../../core/services/cliente.service';
import { ServicioService } from '../../../core/services/servicio.service';
import { SERVICIOS_DISPONIBLES } from '../../../core/models/servicio.model';
import { Cliente } from '../../../core/models/cliente.model';
import { NotificationService } from '../../../shared/notification.service';
import { extractErrorMessage } from '../../../shared/api-error';

type EstadoCliente = 'inicial' | 'buscando' | 'encontrado' | 'no-encontrado';

@Component({
  selector: 'app-servicio-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './servicio-form.component.html',
})
export class ServicioFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly clienteService = inject(ClienteService);
  private readonly servicioService = inject(ServicioService);
  private readonly notificationService = inject(NotificationService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly serviciosDisponibles = SERVICIOS_DISPONIBLES;
  readonly guardando = signal(false);
  readonly estadoCliente = signal<EstadoCliente>('inicial');
  readonly clienteEncontrado = signal<Cliente | null>(null);

  readonly form = this.fb.nonNullable.group({
    identificacion: ['', [Validators.required, Validators.maxLength(20)]],
    servicio: ['', [Validators.required]],
    fechaInicio: ['', [Validators.required]],
    ultimaFacturacion: ['', [Validators.required]],
    ultimoPago: [0, [Validators.required, Validators.min(0)]],
  });

  constructor() {
    const identificacionPrellenada = this.route.snapshot.queryParamMap.get('identificacion');
    if (identificacionPrellenada) {
      this.form.controls.identificacion.setValue(identificacionPrellenada);
      this.verificarCliente(identificacionPrellenada);
    }

    this.form.controls.identificacion.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged())
      .subscribe((identificacion) => this.verificarCliente(identificacion));
  }

  private verificarCliente(identificacion: string): void {
    this.clienteEncontrado.set(null);

    if (!identificacion) {
      this.estadoCliente.set('inicial');
      return;
    }

    this.estadoCliente.set('buscando');
    this.clienteService.getById(identificacion).subscribe({
      next: (cliente) => {
        this.clienteEncontrado.set(cliente);
        this.estadoCliente.set('encontrado');
      },
      error: () => {
        this.estadoCliente.set('no-encontrado');
      },
    });
  }

  guardar(): void {
    if (this.form.invalid || this.estadoCliente() !== 'encontrado') {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.servicioService.create(this.form.getRawValue()).subscribe({
      next: () => {
        this.notificationService.showSuccess('Servicio contratado correctamente');
        this.router.navigate(['/consulta'], {
          queryParams: { identificacion: this.form.controls.identificacion.value },
        });
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
        this.guardando.set(false);
      },
    });
  }
}
