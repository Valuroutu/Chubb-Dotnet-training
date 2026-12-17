import { Component, inject } from '@angular/core';
import { PolicyData } from '../policy-data';

interface Data {
  policyId: string;
  policyName: string;
  policyType: string;
  customerName: string;
  coverageAmount: number;
  premiumAmount: number;
  startDate: string;
  endDate: string;
  policyStatus: string;
}

@Component({
  imports: [],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {

  policyData = inject(PolicyData);
  policies: Data[] = this.policyData.policies;
  

}