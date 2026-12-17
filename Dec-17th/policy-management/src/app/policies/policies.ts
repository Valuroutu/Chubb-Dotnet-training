import { Component,inject } from '@angular/core';
import { PolicyData } from '../policy-data';
import { RouterModule, RouterLink } from '@angular/router';

export interface Data {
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
  imports: [RouterModule, RouterLink],
  selector: 'app-policies',
  styleUrl: './policies.css',
  templateUrl: './policies.html',
})
export class Policies {
  policyData = inject(PolicyData);
  policies: Data[] = this.policyData.policies;

  editPolicy(policyId: string) {
    // Implement edit logic here

    console.log(`Editing policy with ID: ${policyId}`);
  }

  deletePolicy(policyId: string) {
    // Implement delete logic here
    this.policyData.policies = this.policyData.policies.filter(policy => policy.policyId !== policyId);
    console.log(`Deleted policy with ID: ${policyId}`);
  }

}
