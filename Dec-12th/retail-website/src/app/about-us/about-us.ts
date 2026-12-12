import { Component } from '@angular/core';
/* import { RouterLink } from '@angular/router'; */

@Component({
  imports: [],
  selector: 'app-about-us',
  styleUrl: './about-us.css',
  templateUrl: './about-us.html',
})
export class AboutUs {
  companyName = 'Retail Shopping Pvt. Ltd.';

  description = 'We are an online shopping platform dedicated to providing high-quality products at affordable prices. Our goal is to make shopping simple, convenient, and enjoyable for everyone.';

  mission = 'To provide customers with quality products, affordable prices, and an excellent shopping experience.';

  vision = 'To become a trusted online shopping destination by delivering customer satisfaction and building long-term relationships.';

  values = [
    'Customer Satisfaction',
    'Quality Products',
    'Affordable Prices',
    'Trust and Transparency',
    'Fast and Reliable Delivery'
  ];

  reasons = [
    {
      title: 'Quality Products',
      description: 'We provide carefully selected products to meet customer expectations.'
    },
    {
      title: 'Affordable Prices',
      description: 'We offer products at competitive and reasonable prices.'
    },
    {
      title: 'Secure Shopping',
      description: 'We aim to provide a safe and reliable shopping experience.'
    },
    {
      title: 'Customer Support',
      description: 'Our support team is always ready to help our customers.'
    }
  ];
}
