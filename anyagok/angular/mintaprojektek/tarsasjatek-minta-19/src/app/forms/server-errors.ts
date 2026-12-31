import { HttpErrorResponse } from '@angular/common/http';
import { FieldTree, ValidationError } from '@angular/forms/signals';
import { ValidationErrorBody } from '../models/api-response.model';

// A Laravel 422-es válaszának hibái az űrlap mezőire.
// fields: melyik API kulcs melyik űrlapmezőé (pl. minPlayers → gameForm.players.min).
// Ami nincs a listában, vagy nem 422-es hiba, a gyökérmezőre (root) kerül.
export function serverErrors(
  err: HttpErrorResponse,
  root: FieldTree<unknown>,
  fields: Record<string, FieldTree<unknown>>,
  fallbackMessage: string,
): ValidationError.WithOptionalFieldTree[] {
  if (err.status !== 422) {
    return [{ kind: 'server', message: fallbackMessage, fieldTree: root }];
  }
  const body = err.error as ValidationErrorBody;
  return Object.entries(body.errors).map(([key, messages]) => ({
    kind: 'server',
    message: messages[0],
    fieldTree: fields[key] ?? root,
  }));
}
