import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  it('creates the shell with its router outlet', async () => {
    await TestBed.configureTestingModule({ imports: [App] }).compileComponents();
    const fixture = TestBed.createComponent(App);
    expect(fixture.nativeElement.querySelector('router-outlet')).not.toBeNull();
  });
});
