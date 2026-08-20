export const SERVICIOS_DISPONIBLES = [
  'Internet 200 MB',
  'Internet 400 MB',
  'Internet 600 MB',
  'Directv Go',
  'Paramount+',
  'Win+',
] as const;

export interface Servicio {
  identificacion: string;
  servicio: string;
  fechaInicio: string;
  ultimaFacturacion: string;
  ultimoPago: number;
}

export interface ServicioCreateRequest {
  identificacion: string;
  servicio: string;
  fechaInicio: string;
  ultimaFacturacion: string;
  ultimoPago: number;
}

export interface ServicioUpdateRequest {
  fechaInicio: string;
  ultimaFacturacion: string;
  ultimoPago: number;
}

export interface ClienteDetalle {
  identificacion: string;
  nombres: string;
  apellidos: string;
  tipoIdentificacion: string;
  fechaNacimiento: string;
  numeroCelular: string;
  correoElectronico: string;
  servicios: Servicio[];
}
