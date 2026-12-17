import { Service } from '@angular/core';

@Service()
export class PolicyData {

policies = [
  {
    policyId: 'POL001',
    policyName: 'Health Secure Plus',
    policyType: 'Health',
    customerName: 'Santosh Kumar',
    coverageAmount: 500000,
    premiumAmount: 8500,
    startDate: '2026-01-01',
    endDate: '2027-01-01',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL002',
    policyName: 'Life Protection Plan',
    policyType: 'Life',
    customerName: 'Rahul Sharma',
    coverageAmount: 5000000,
    premiumAmount: 12000,
    startDate: '2026-02-01',
    endDate: '2056-02-01',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL003',
    policyName: 'Car Shield Insurance',
    policyType: 'Vehicle',
    customerName: 'Priya Reddy',
    coverageAmount: 1000000,
    premiumAmount: 15000,
    startDate: '2026-03-01',
    endDate: '2027-03-01',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL004',
    policyName: 'Home Secure Plan',
    policyType: 'Home',
    customerName: 'Arjun Kumar',
    coverageAmount: 2500000,
    premiumAmount: 4500,
    startDate: '2026-01-15',
    endDate: '2027-01-15',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL005',
    policyName: 'Family Health Cover',
    policyType: 'Health',
    customerName: 'Sneha Rao',
    coverageAmount: 1000000,
    premiumAmount: 14000,
    startDate: '2026-05-01',
    endDate: '2027-05-01',
    policyStatus: 'Pending'
  },
  {
    policyId: 'POL006',
    policyName: 'Term Life Advantage',
    policyType: 'Life',
    customerName: 'Kiran Kumar',
    coverageAmount: 7500000,
    premiumAmount: 18000,
    startDate: '2026-04-01',
    endDate: '2056-04-01',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL007',
    policyName: 'Two Wheeler Protection',
    policyType: 'Vehicle',
    customerName: 'Naveen Reddy',
    coverageAmount: 200000,
    premiumAmount: 2500,
    startDate: '2025-01-01',
    endDate: '2026-01-01',
    policyStatus: 'Expired'
  },
  {
    policyId: 'POL008',
    policyName: 'Travel Safe Insurance',
    policyType: 'Travel',
    customerName: 'Ananya Sharma',
    coverageAmount: 1000000,
    premiumAmount: 3000,
    startDate: '2026-06-01',
    endDate: '2027-06-01',
    policyStatus: 'Active'
  },
  {
    policyId: 'POL009',
    policyName: 'Critical Care Shield',
    policyType: 'Health',
    customerName: 'Vikram Singh',
    coverageAmount: 2000000,
    premiumAmount: 22000,
    startDate: '2026-07-01',
    endDate: '2027-07-01',
    policyStatus: 'Pending'
  },
  {
    policyId: 'POL010',
    policyName: 'Retirement Income Plan',
    policyType: 'Life',
    customerName: 'Deepak Verma',
    coverageAmount: 3000000,
    premiumAmount: 25000,
    startDate: '2026-08-01',
    endDate: '2051-08-01',
    policyStatus: 'Active'
  }
];

}
