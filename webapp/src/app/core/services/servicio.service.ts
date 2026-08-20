import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Servicio, ServicioCreateRequest, ServicioUpdateRequest } from '../models/servicio.model';

@Injectable({ providedIn: 'root' })
export class ServicioService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/servicios`;
  private readonly clientesUrl = `${environment.apiUrl}/clientes`;

  getByCliente(identificacion: string): Observable<Servicio[]> {
    return this.http.get<Servicio[]>(
      `${this.clientesUrl}/${encodeURIComponent(identificacion)}/servicios`,
    );
  }

  create(servicio: ServicioCreateRequest): Observable<Servicio> {
    return this.http.post<Servicio>(this.baseUrl, servicio);
  }

  update(identificacion: string, servicio: string, dto: ServicioUpdateRequest): Observable<Servicio> {
    return this.http.put<Servicio>(
      `${this.baseUrl}/${encodeURIComponent(identificacion)}/${encodeURIComponent(servicio)}`,
      dto,
    );
  }

  delete(identificacion: string, servicio: string): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${encodeURIComponent(identificacion)}/${encodeURIComponent(servicio)}`,
    );
  }
}
