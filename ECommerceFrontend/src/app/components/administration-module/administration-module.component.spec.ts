import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdministrationModule } from './administration-module.component';


describe('UserProfileComponent', () => {
  let component: AdministrationModule;
  let fixture: ComponentFixture<AdministrationModule>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [AdministrationModule]
    });
    fixture = TestBed.createComponent(AdministrationModule);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
