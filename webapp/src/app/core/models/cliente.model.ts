export type TipoIdentificacion = 'CC' | 'TI' | 'CE' | 'RC';

export const TIPOS_IDENTIFICACION: { valor: TipoIdentificacion; etiqueta: string }[] = [
  { valor: 'CC', etiqueta: 'Cédula de ciudadanía' },
  { valor: 'TI', etiqueta: 'Tarjeta de identidad' },
  { valor: 'CE', etiqueta: 'Cédula de extranjería' },
  { valor: 'RC', etiqueta: 'Registro civil' },
];

export interface Cliente {
  identificacion: string;
  nombres: string;
  apellidos: string;
  tipoIdentificacion: string;
  fechaNacimiento: string;
  numeroCelular: string;
  correoElectronico: string;
}

export type ClienteCreateRequest = Cliente;

export type ClienteUpdateRequest = Omit<Cliente, 'identificacion'>;
