import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { Auth } from '../auth';
import { Dashboard } from './dashboard';

describe('Dashboard', () => {
  let component: Dashboard;
  let fixture: ComponentFixture<Dashboard>;

  beforeEach(async () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
    await TestBed.configureTestingModule({
      imports: [Dashboard],
      providers: [provideHttpClient(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(Dashboard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  afterEach(() => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('role');
  });

  it('shows the summary link only for logged-in admins', () => {
    const auth = TestBed.inject(Auth);
    auth.token.set('token');
    auth.role.set('user');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Summary');

    auth.role.set('admin');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Summary');

    auth.logout();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).not.toContain('Summary');
  });
});
