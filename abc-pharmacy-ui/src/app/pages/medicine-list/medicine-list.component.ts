import { Component } from '@angular/core';
import { MedicineService } from 'src/app/services/medicine.service';
import { ColDef } from 'ag-grid-community';
import { GridApi } from 'ag-grid-community';
import { Medicine } from 'src/app/models/medicine.model';

@Component({
  selector: 'app-medicine-list',
  templateUrl: './medicine-list.component.html',
  styleUrls: ['./medicine-list.component.scss']
})
export class MedicineListComponent {

  columnDefs: ColDef[] = [
    {
      field: 'fullName',
      headerName: 'Medicine Name',
      sortable: true,
      filter: true
    },
    {
      field: 'brand',
      sortable: true,
      filter: true,
      getQuickFilterText: params => {
        return '';
      }
    },
    {
      field: 'expiryDate',
      headerName: 'Expiry Date',
      sortable: true,
      valueFormatter: params => new Date(params.value).toLocaleDateString(),
      getQuickFilterText: params => {
        return '';
      }
    },
    {
      field: 'quantity',
      sortable: true,
      getQuickFilterText: params => {
        return '';
      }
    },
    {
      field: 'price',
      sortable: true,
      valueFormatter: params => Number(params.value).toFixed(2),
      getQuickFilterText: params => {
        return '';
      }
    }
  ];
  medicines: Medicine[] = [];
  searchText = '';
  private gridApi!: GridApi;

  constructor(private medicineService: MedicineService) {

  }

  onGridReady(params: any) {
    this.gridApi = params.api;
    this.gridApi.sizeColumnsToFit();

    this.medicineService.getMedicines().subscribe((response) => {
      this.medicines = response;
    });
  }

  onSearch(): void {
    this.gridApi.setGridOption(
      'quickFilterText',
      this.searchText
    );
  }

  rowClassRules = {
    'expiry-warning': (params: any) => {

      const expiry = new Date(params.data.expiryDate);

      const days = (expiry.getTime() - Date.now()) / (1000 * 60 * 60 * 24);

      return days < 30;
    },

    'stock-warning': (params: any) => {
      return params.data.quantity < 10
    }
  };
}
