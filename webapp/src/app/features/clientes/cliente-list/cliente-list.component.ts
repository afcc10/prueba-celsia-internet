import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ClienteService } from '../../../core/services/cliente.service';
import { Cliente } from '../../../core/models/cliente.model';
import { NotificationService } from '../../../shared/notification.service';
import { extractErrorMessage } from '../../../shared/api-error';

@Component({
  selector: 'app-cliente-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './cliente-list.component.html',
})
export class ClienteListComponent {
  private readonly clienteService = inject(ClienteService);
  private readonly notificationService = inject(NotificationService);

  readonly clientes = signal<Cliente[]>([]);
  readonly cargando = signal(true);

  constructor() {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.clienteService.getAll().subscribe({
      next: (clientes) => {
        this.clientes.set(clientes);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
        this.cargando.set(false);
      },
    });
  }

  eliminar(cliente: Cliente): void {
    if (!confirm(`¿Eliminar al cliente ${cliente.identificacion} - ${cliente.nombres} ${cliente.apellidos}?`)) {
      return;
    }

    this.clienteService.delete(cliente.identificacion).subscribe({
      next: () => {
        this.notificationService.showSuccess('Cliente eliminado correctamente');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => {
        this.notificationService.showError(extractErrorMessage(error));
      },
    });
  }
}
