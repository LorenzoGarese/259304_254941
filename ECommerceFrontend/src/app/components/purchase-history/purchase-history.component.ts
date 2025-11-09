import { Component, OnInit } from '@angular/core';
import { Observable, catchError, of, take } from 'rxjs';
import { Purchase } from 'src/app/models/purchase';
import { PurchaseService } from 'src/app/services/purchase.service';

@Component({
  selector: 'app-purchase-history',
  templateUrl: './purchase-history.component.html',
  styleUrls: ['./purchase-history.component.css']
})
export class PurchaseHistoryComponent implements OnInit {
  purchases: Purchase[] = [];
  purchases$!: Observable<Purchase[]>;

  constructor(private _purchaseService: PurchaseService) {}

  ngOnInit(): void {
    this._purchaseService.getPurchases().pipe(
      take(1),
      catchError((err) => {
        console.log({err});
        return of(err);
      }),
    )
    .subscribe((purchases: Purchase[]) => {
      this.setPurchases(purchases);
    });
  }

  private setPurchases = (purchases: Purchase[] | undefined) => {
    if (!purchases) {
      this.purchases = [];
    } else {
      this.purchases = purchases;
    }
  };
}
