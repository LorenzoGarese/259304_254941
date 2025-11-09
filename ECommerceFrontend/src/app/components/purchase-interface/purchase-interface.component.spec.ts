import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PurchaseInterfaceComponent } from './purchase-interface.component';

describe('PurchaseInterfaceComponent', () => {
  let component: PurchaseInterfaceComponent;
  let fixture: ComponentFixture<PurchaseInterfaceComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PurchaseInterfaceComponent]
    });
    fixture = TestBed.createComponent(PurchaseInterfaceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
