// A Laravel API Resource a választ egy data kulcs alá teszi:
// { "data": { …egy játék… } } vagy { "data": [ …játékok… ] }
export interface ApiResponse<T> {
  data: T;
}

// Ezzel a függvénnyel a httpResource parse beállítása kicsomagolja a választ
export function unwrap<T>(raw: unknown): T {
  return (raw as ApiResponse<T>).data;
}

// A Laravel 422-es válaszának törzse: mezőnként egy vagy több üzenet
export interface ValidationErrorBody {
  message: string;
  errors: Record<string, string[]>;
}
