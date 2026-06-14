import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MedicineService } from 'src/app/services/medicine.service';

@Component({
  selector: 'app-medicine-form',
  templateUrl: './medicine-form.component.html',
  styleUrls: ['./medicine-form.component.scss']
})
export class MedicineFormComponent implements OnInit {
  medicineForm!: FormGroup;

  constructor(private fb: FormBuilder,
    private medicineService: MedicineService,
    private router: Router) {
  }

  ngOnInit(): void {
    this.medicineForm = this.fb.group({
      fullName: ['', Validators.required],
      notes: [''],
      expiryDate: ['', Validators.required],
      quantity: [0, [Validators.required, Validators.min(0)]],
      price: [0, [Validators.required, Validators.min(0)]],
      brand: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.medicineForm.invalid) {
      this.medicineForm.markAllAsTouched();
      return;
    }
    // save logic
    this.medicineService.addMedicine(this.medicineForm.value).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (err) => {
        console.error('Error adding medicine:', err);
        alert(err.error?.Message || 'An error occurred while adding the medicine. Please try again.');
      }
    });
  }
}
