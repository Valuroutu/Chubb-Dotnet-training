import { Component, inject } from '@angular/core';
import { PolicyData } from '../policy-data';
import { ActivatedRoute, RouterLink ,RouterModule} from '@angular/router';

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
  selector: 'app-policies-details',
  styleUrl: './policies-details.css',
  templateUrl: './policies-details.html',
})
export class PoliciesDetails {

  policyData = inject(PolicyData);
  route = inject(ActivatedRoute);

  policyId = this.route.snapshot.paramMap.get('policyId') ?? '';

  policies: Data[] = this.policyData.policies;

  getPolicyById(policyId: string): Data | undefined {
    return this.policies.find(policy => policy.policyId === policyId);
  }

}