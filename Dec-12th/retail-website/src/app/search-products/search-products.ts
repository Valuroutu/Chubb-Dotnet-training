import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-search-products',
  styleUrl: './search-products.css',
  templateUrl: './search-products.html',
})
export class SearchProducts {
  products = [
  {
    name: 'Laptop',
    price: 100000,
    image: 'https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400',
    category: 'Electronics',
    rating: 4.5,
    description: 'High-performance laptop for work and gaming'
  },
  {
    name: 'Smartphone',
    price: 50000,
    image: 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400',
    category: 'Mobiles',
    rating: 4.6,
    description: 'Latest smartphone with excellent camera'
  },
  {
    name: 'Tablet',
    price: 30000,
    image: 'https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400',
    category: 'Electronics',
    rating: 4.3,
    description: 'Portable tablet for entertainment and study'
  },
  {
    name: 'Smart Watch',
    price: 20000,
    image: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400',
    category: 'Wearables',
    rating: 4.2,
    description: 'Smart watch with fitness tracking'
  },
  {
    name: 'Necklace',
    price: 10000,
    image: 'https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=400',
    category: 'Jewellery',
    rating: 4.4,
    description: 'Elegant necklace for special occasions'
  },
  {
    name: 'Wireless Headphones',
    price: 5000,
    image: 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400',
    category: 'Electronics',
    rating: 4.5,
    description: 'Wireless headphones with noise cancellation'
  },
  {
    name: 'Bluetooth Speaker',
    price: 3500,
    image: 'https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=400',
    category: 'Electronics',
    rating: 4.1,
    description: 'Portable speaker with powerful sound'
  },
  {
    name: 'Gaming Mouse',
    price: 1500,
    image: 'https://images.unsplash.com/photo-1527814050087-3793815479db?w=400',
    category: 'Accessories',
    rating: 4.3,
    description: 'Precision gaming mouse with RGB lighting'
  },
  {
    name: 'Mechanical Keyboard',
    price: 4000,
    image: 'https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400',
    category: 'Accessories',
    rating: 4.6,
    description: 'Mechanical keyboard for comfortable typing'
  },
  {
    name: 'Digital Camera',
    price: 45000,
    image: 'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=400',
    category: 'Electronics',
    rating: 4.7,
    description: 'Professional digital camera for photography'
  },
  {
    name: 'Running Shoes',
    price: 3000,
    image: 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400',
    category: 'Fashion',
    rating: 4.2,
    description: 'Comfortable shoes for everyday running'
  },
  {
    name: 'Men T-Shirt',
    price: 799,
    image: 'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400',
    category: 'Fashion',
    rating: 4.0,
    description: 'Casual cotton T-shirt'
  },
  {
    name: 'Women Handbag',
    price: 2500,
    image: 'https://images.unsplash.com/photo-1584917865442-de89df76afd3?w=400',
    category: 'Fashion',
    rating: 4.4,
    description: 'Stylish handbag for everyday use'
  },
  {
    name: 'Sunglasses',
    price: 1200,
    image: 'https://images.unsplash.com/photo-1511499767150-a48a237f0083?w=400',
    category: 'Fashion',
    rating: 4.1,
    description: 'Trendy UV-protection sunglasses'
  },
  {
    name: 'Wrist Watch',
    price: 6000,
    image: 'https://images.unsplash.com/photo-1524592094714-0f0654e20314?w=400',
    category: 'Accessories',
    rating: 4.5,
    description: 'Classic wrist watch with premium design'
  },
  {
    name: 'Office Chair',
    price: 8500,
    image: 'https://images.unsplash.com/photo-1505843490538-5133c6c7d0e1?w=400',
    category: 'Furniture',
    rating: 4.3,
    description: 'Ergonomic chair for office work'
  },
  {
    name: 'Study Table',
    price: 7000,
    image: 'https://images.unsplash.com/photo-1497366754035-f200968a6e72?w=400',
    category: 'Furniture',
    rating: 4.2,
    description: 'Modern wooden study table'
  },
  {
    name: 'Air Conditioner',
    price: 35000,
    image: 'https://images.unsplash.com/photo-1631545806609-8f7f7a3e2a17?w=400',
    category: 'Home Appliances',
    rating: 4.4,
    description: 'Energy-efficient split air conditioner'
  },
  {
    name: 'Refrigerator',
    price: 28000,
    image: 'https://images.unsplash.com/photo-1571175443880-49e1d25b2bc5?w=400',
    category: 'Home Appliances',
    rating: 4.5,
    description: 'Double-door refrigerator'
  },
  {
    name: 'Microwave Oven',
    price: 12000,
    image: 'https://images.unsplash.com/photo-1574269909862-7e1d70bb8078?w=400',
    category: 'Home Appliances',
    rating: 4.1,
    description: 'Easy-to-use microwave oven'
  },
  {
    name: 'Coffee Maker',
    price: 4500,
    image: 'https://images.unsplash.com/photo-1517668808822-9ebb02f2a0e6?w=400',
    category: 'Kitchen',
    rating: 4.3,
    description: 'Automatic coffee maker for home'
  },
  {
    name: 'Water Bottle',
    price: 500,
    image: 'https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=400',
    category: 'Kitchen',
    rating: 4.0,
    description: 'Reusable stainless steel water bottle'
  },
  {
    name: 'Backpack',
    price: 1800,
    image: 'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=400',
    category: 'Accessories',
    rating: 4.2,
    description: 'Spacious backpack for college and travel'
  },
  {
    name: 'Novel Book',
    price: 450,
    image: 'https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400',
    category: 'Books',
    rating: 4.6,
    description: 'Popular fiction novel'
  },
  {
    name: 'Desk Lamp',
    price: 1200,
    image: 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400',
    category: 'Home Decor',
    rating: 4.1,
    description: 'LED desk lamp for studying'
  }
];
activatedRoutes=inject(ActivatedRoute);
name=this.activatedRoutes.snapshot.queryParams['name'];
filteredProducts=this.products.filter(product=>product.name.toLowerCase().includes(this.name.toLowerCase()));

}
