import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ClienteService } from '../../core/services/cliente.service';
import { ServicioService } from '../../core/services/servicio.service';
import { ClienteDetalle, Servicio } from '../../core/models/servicio.model';
import { NotificationService } from '../../shared/notification.service';
import { extractErrorMessage } from '../../shared/api-error';

@Component({
  selector: 'app-consulta',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './consulta.component.html',
})
export class ConsultaComponent {
  private readonly fb = inject(FormBuilder);
  private readonly clienteService = inject(ClienteService);
  private readonly servicioService = inject(ServicioService);
  private readonly notificationService = inject(NotificationService);
  private readonly route = inject(ActivatedRoute);

  readonly identificacionCtrl = this.fb.nonNullable.control('', [Validators.required]);
  readonly buscando = signal(false);
  readonly buscado = signal(false);
  readonly cliente = signal<ClienteDetalle | null>(null);
  readonly servicioEnEdicion = signal<string | null>(null);

  readonly edicionForm = this.fb.nonNullable.group({
    fechaInicio: ['', [Validators.required]],
    ultimaFacturacion: ['', [Validators.required]],
    ultimoPago: [0, [Validators.required, Validators.min(0)]],
  });

  constructor() {
    const identificacion = this.route.snapshot.queryParamMap.get('identificacion');
    if (identificacion) {
      this.identificacionCtrl.setValue(identificacion);
      this.buscar();
    }
  }

  buscar(): void {
    if (this.identificacionCtrl.invalid) {
      this.identificacionCtrl.markAsTouched();
      return;
    }

    this.buscando.set(true);
    this.buscado.set(false);
    this.cliente.set(null);

    this.clienteService.getDetalle(this.identificacionCtrl.value).subscribe({
      next: (detalle) => {
        this.cliente.set(detalle);
        this.buscando.set(false);
        this.buscado.set(true);
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
        this.buscando.set(false);
        this.buscado.set(true);
      },
    });
  }

  editar(servicio: Servicio): void {
    this.servicioEnEdicion.set(servicio.servicio);
    this.edicionForm.setValue({
      fechaInicio: servicio.fechaInicio,
      ultimaFacturacion: servicio.ultimaFacturacion,
      ultimoPago: servicio.ultimoPago,
    });
  }

  cancelarEdicion(): void {
    this.servicioEnEdicion.set(null);
  }

  guardarEdicion(servicio: Servicio): void {
    if (this.edicionForm.invalid) {
      this.edicionForm.markAllAsTouched();
      return;
    }

    this.servicioService
      .update(servicio.identificacion, servicio.servicio, this.edicionForm.getRawValue())
      .subscribe({
        next: () => {
          this.notificationService.showSuccess('Servicio actualizado correctamente');
          this.servicioEnEdicion.set(null);
          this.buscar();
        },
        error: (error: HttpErrorResponse) => {
          this.notificationService.showError(extractErrorMessage(error));
        },
      });
  }

  eliminar(servicio: Servicio): void {
    if (!confirm(`¿Eliminar el servicio "${servicio.servicio}" del cliente ${servicio.identificacion}?`)) {
      return;
    }

    this.servicioService.delete(servicio.identificacion, servicio.servicio).subscribe({
      next: () => {
        this.notificationService.showSuccess('Servicio eliminado correctamente');
        this.buscar();
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
      },
    });
  }
}
