import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { PurchaseService } from '../../services/purchase';
import { CommonModule, DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-purchase-bill',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  providers: [DecimalPipe],
  templateUrl: './purchase-bill.html',
  styleUrls: ['./purchase-bill.css']
})
export class PurchaseBillComponent implements OnInit {
  billForm: FormGroup;
  items = ["Mango", "Apple", "Banana", "Orange", "Grapes", "Kiwi", "Strawberry"];
  locations: any[] = [];
  tableData: any[] = [];
  
  totalItems = 0;
  totalQty = 0;
  netTotal = 0;

  constructor(
    private fb: FormBuilder,
    private purchaseService: PurchaseService,
    private router: Router
  ) {
    this.billForm = this.fb.group({
      item: ['', Validators.required],
      batch: ['', Validators.required],
      standardCost: [0, [Validators.required, Validators.min(0)]],
      standardPrice: [0, [Validators.required, Validators.min(0)]],
      qty: [0, [Validators.required, Validators.min(1)]],
      discount: [0, [Validators.required, Validators.min(0), Validators.max(100)]],
      totalCost: [{ value: 0, disabled: true }],
      totalSelling: [{ value: 0, disabled: true }]
    });
  }

  ngOnInit() {
    this.loadLocations();
  }

  loadLocations() {
    this.purchaseService.getLocations().subscribe({
      next: (data) => {
        this.locations = data;
      },
      error: (err) => {
        console.error('Error loading locations', err);
      }
    });
  }

  onItemChange() {
    // Reset fields if needed when item changes.
  }

  calculateMargin(): number {
    const cost = this.billForm.get('standardCost')?.value || 0;
    const price = this.billForm.get('standardPrice')?.value || 0;
    return price - cost;
  }

  updateTotals() {
    const cost = this.billForm.get('standardCost')?.value || 0;
    const price = this.billForm.get('standardPrice')?.value || 0;
    const qty = this.billForm.get('qty')?.value || 0;
    const discountPercent = this.billForm.get('discount')?.value || 0;

    const totalCostBeforeDiscount = cost * qty;
    const discountAmount = (discountPercent / 100) * totalCostBeforeDiscount;
    const totalCost = totalCostBeforeDiscount - discountAmount;
    const totalSelling = price * qty;

    this.billForm.patchValue({
      totalCost: totalCost,
      totalSelling: totalSelling
    });
  }

  addItem() {
    if (this.billForm.valid) {
      const formValue = this.billForm.getRawValue();
      this.tableData.push({
        item: formValue.item,
        batch: formValue.batch,
        standardCost: formValue.standardCost,
        standardPrice: formValue.standardPrice,
        qty: formValue.qty,
        discount: formValue.discount,
        totalCost: formValue.totalCost,
        totalSelling: formValue.totalSelling
      });

      this.updateSummary();
      this.billForm.reset({
        item: '',
        batch: '',
        standardCost: 0,
        standardPrice: 0,
        qty: 0,
        discount: 0,
        totalCost: 0,
        totalSelling: 0
      });
    }
  }

  removeItem(index: number) {
    this.tableData.splice(index, 1);
    this.updateSummary();
  }

  updateSummary() {
    this.totalItems = this.tableData.length;
    this.totalQty = this.tableData.reduce((acc, row) => acc + row.qty, 0);
    this.netTotal = this.tableData.reduce((acc, row) => acc + row.totalCost, 0);
  }

  submit() {
    if (this.tableData.length === 0) {
      alert('Please add at least one item to the bill.');
      return;
    }

    const payload = {
      items: this.tableData
    };

    this.purchaseService.submitBill(payload).subscribe({
      next: (res) => {
        alert('Bill submitted successfully!');
        this.tableData = [];
        this.updateSummary();
      },
      error: (err) => {
        console.error('Error submitting bill', err);
        alert('Failed to submit bill.');
      }
    });
  }

  logout() {
    this.router.navigate(['/login']);
  }
}
