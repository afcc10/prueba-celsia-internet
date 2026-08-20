import { HttpErrorResponse } from '@angular/common/http';

interface ValidationProblemDetails {
  title?: string;
  errors?: Record<string, string[]>;
}

interface MensajeError {
  mensaje?: string;
}

/** Extrae un mensaje legible de las respuestas de error de la API (409/404/400/500). */
export function extractErrorMessage(error: HttpErrorResponse): string {
  const body = error.error as MensajeError & ValidationProblemDetails | undefined;

  if (body?.mensaje) {
    return body.mensaje;
  }

  if (body?.errors) {
    return Object.values(body.errors).flat().join(' ');
  }

  if (body?.title) {
    return body.title;
  }

  return 'No fue posible completar la operación. Intenta nuevamente.';
}
