import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ClienteService } from '../../../core/services/cliente.service';
import { TIPOS_IDENTIFICACION } from '../../../core/models/cliente.model';
import { NotificationService } from '../../../shared/notification.service';
import { extractErrorMessage } from '../../../shared/api-error';

@Component({
  selector: 'app-cliente-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './cliente-form.component.html',
})
export class ClienteFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly clienteService = inject(ClienteService);
  private readonly notificationService = inject(NotificationService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly tiposIdentificacion = TIPOS_IDENTIFICACION;
  readonly modoEdicion = signal(false);
  readonly guardando = signal(false);

  readonly form = this.fb.nonNullable.group({
    identificacion: ['', [Validators.required, Validators.maxLength(20)]],
    nombres: ['', [Validators.required, Validators.maxLength(80)]],
    apellidos: ['', [Validators.required, Validators.maxLength(80)]],
    tipoIdentificacion: ['', [Validators.required]],
    fechaNacimiento: ['', [Validators.required]],
    numeroCelular: ['', [Validators.required, Validators.maxLength(20)]],
    correoElectronico: ['', [Validators.required, Validators.email, Validators.maxLength(80)]],
  });

  constructor() {
    const identificacion = this.route.snapshot.paramMap.get('identificacion');
    if (identificacion) {
      this.modoEdicion.set(true);
      this.form.controls.identificacion.disable();
      this.clienteService.getById(identificacion).subscribe({
        next: (cliente) => this.form.patchValue(cliente),
        error: (error: HttpErrorResponse) => this.notificationService.showError(extractErrorMessage(error)),
      });
    }
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    const valor = this.form.getRawValue();

    const request$ = this.modoEdicion()
      ? this.clienteService.update(valor.identificacion, valor)
      : this.clienteService.create(valor);

    request$.subscribe({
      next: () => {
        this.notificationService.showSuccess(
          this.modoEdicion() ? 'Cliente actualizado correctamente' : 'Cliente creado correctamente',
        );
        this.router.navigate(['/clientes']);
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
        this.guardando.set(false);
      },
    });
  }
}
