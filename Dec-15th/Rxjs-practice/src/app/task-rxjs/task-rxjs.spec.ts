import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TaskRxjs } from './task-rxjs';

describe('TaskRxjs', () => {
  let component: TaskRxjs;
  let fixture: ComponentFixture<TaskRxjs>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskRxjs],
    }).compileComponents();

    fixture = TestBed.createComponent(TaskRxjs);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
