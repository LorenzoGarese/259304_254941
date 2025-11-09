import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';


@Component({
  selector: 'app-promotion-item',
  templateUrl: './promotion-item.component.html',
  styleUrls: ['./promotion-item.component.css']
})
export class PromotionItemComponent implements OnInit {

  promotionId: number = 0; 
  @Input() public promotion: string | undefined;

  constructor(
  ) {}

  ngOnInit() {
    console.log(this.promotion);
  }

  public deletePromotion(): void {
    console.log('Deleting promotion:', this.promotion);
  }
}