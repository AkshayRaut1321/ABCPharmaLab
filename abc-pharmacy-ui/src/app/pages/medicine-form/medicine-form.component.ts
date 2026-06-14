import { Component } from '@angular/core';
import { MedicineService } from 'src/app/services/medicine.service';

@Component({
  selector: 'app-medicine-form',
  templateUrl: './medicine-form.component.html',
  styleUrls: ['./medicine-form.component.scss']
})
export class MedicineFormComponent {
  /**
   *
   */
  constructor(private medicineService: MedicineService) {
  }

  getMedicines() {
    this.medicineService.getMedicines().subscribe((medicines) => {
      console.log(medicines);
    });
  }
}
