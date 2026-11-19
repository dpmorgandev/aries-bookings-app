import { TestBed } from '@angular/core/testing';
import { Observable, of, throwError } from 'rxjs';
import { SessionCache } from './session-cache';

// web-architecture C5a, testing C9. Values are seed rows (Thames, Kew).
const resources = [
  { id: '00000000-0000-4000-8000-200000000002', name: 'Thames' },
  { id: '00000000-0000-4000-8000-200000000003', name: 'Kew' },
];

describe('SessionCache', () => {
  let cache: SessionCache;
  let loads: number;
  const load = (): Observable<typeof resources> => {
    loads++;
    return of(resources);
  };

  beforeEach(() => {
    cache = TestBed.inject(SessionCache);
    loads = 0;
  });

  const read = <T>(o: Observable<T>) => {
    let value: T | undefined;
    o.subscribe({ next: (v) => (value = v), error: () => undefined });
    return value;
  };

  it('UX-3 · the first get of resources calls load once and returns its value', () => {
    expect(read(cache.get('resources', load))).toEqual(resources);
    expect(loads).toBe(1);
  });

  it('UX-3 · a second get of resources is served from memory', () => {
    read(cache.get('resources', load));

    expect(read(cache.get('resources', load))).toEqual(resources);
    expect(loads).toBe(1);
  });

  it('UX-3 · two subscribers to one get share one load', () => {
    const shared = cache.get('resources', load);
    read(shared);
    read(shared);

    expect(loads).toBe(1);
  });

  it('UX-3 · keys are cached apart: me does not answer resources', () => {
    read(cache.get('me', () => of({ name: 'Priya Shah' })));

    expect(read(cache.get('resources', load))).toEqual(resources);
    expect(loads).toBe(1);
  });

  it('UX-3 · a failed load is not kept: the next get loads again', () => {
    read(cache.get('resources', () => {
      loads++;
      return throwError(() => new Error('offline'));
    }));

    expect(read(cache.get('resources', load))).toEqual(resources);
    expect(loads).toBe(2);
  });

  it('UX-3 · clear forgets everything: the next get loads again', () => {
    read(cache.get('resources', load));

    cache.clear();
    read(cache.get('resources', load));

    expect(loads).toBe(2);
  });

  it('UX-3 · nothing is written to localStorage or sessionStorage', () => {
    localStorage.clear();
    sessionStorage.clear();

    read(cache.get('resources', load));
    read(cache.get('me', () => of({ name: 'Priya Shah' })));

    expect(localStorage.length).toBe(0);
    expect(sessionStorage.length).toBe(0);
  });
});
