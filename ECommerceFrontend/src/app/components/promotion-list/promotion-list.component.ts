import { Component } from '@angular/core';

@Component({
  selector: 'app-promotion-list',
  templateUrl: './promotion-list.component.html',
  styleUrls: ['./promotion-list.component.css']
})
export class PromotionListComponent {
  promotionName: string = '';
  error: string = '';

  public createPromotion(): void {
    if (this.promotionName.trim() !== '') {
      console.log('Promotion created:', this.promotionName);
      this.promotionName = '';
    } else {
      this.error='Error creating promotion';
    }
  }
}
