/** api-contract C9 `Page<T>`: `page` from 1, `pageSize` default 25, max 100 (API-4). */
export interface Page<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
