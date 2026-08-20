import { Routes } from '@angular/router';
import { ClienteListComponent } from './features/clientes/cliente-list/cliente-list.component';
import { ClienteFormComponent } from './features/clientes/cliente-form/cliente-form.component';
import { ServicioFormComponent } from './features/servicios/servicio-form/servicio-form.component';
import { ConsultaComponent } from './features/consulta/consulta.component';

export const routes: Routes = [
  { path: '', redirectTo: 'clientes', pathMatch: 'full' },
  { path: 'clientes', component: ClienteListComponent },
  { path: 'clientes/nuevo', component: ClienteFormComponent },
  { path: 'clientes/:identificacion/editar', component: ClienteFormComponent },
  { path: 'servicios/nuevo', component: ServicioFormComponent },
  { path: 'consulta', component: ConsultaComponent },
  { path: '**', redirectTo: 'clientes' },
];
