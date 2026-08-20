import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Cliente, ClienteCreateRequest, ClienteUpdateRequest } from '../models/cliente.model';
import { ClienteDetalle } from '../models/servicio.model';

@Injectable({ providedIn: 'root' })
export class ClienteService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/clientes`;

  getAll(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(this.baseUrl);
  }

  getById(identificacion: string): Observable<Cliente> {
    return this.http.get<Cliente>(`${this.baseUrl}/${encodeURIComponent(identificacion)}`);
  }

  getDetalle(identificacion: string): Observable<ClienteDetalle> {
    return this.http.get<ClienteDetalle>(
      `${this.baseUrl}/${encodeURIComponent(identificacion)}/detalle`,
    );
  }

  create(cliente: ClienteCreateRequest): Observable<Cliente> {
    return this.http.post<Cliente>(this.baseUrl, cliente);
  }

  update(identificacion: string, cliente: ClienteUpdateRequest): Observable<Cliente> {
    return this.http.put<Cliente>(`${this.baseUrl}/${encodeURIComponent(identificacion)}`, cliente);
  }

  delete(identificacion: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${encodeURIComponent(identificacion)}`);
  }
}
