Service Controller
POST /api/services/products/bulk-insert
Body:[
  {
    "id": 1,
    "sku": "TOY-001",
    "name": "Musical Toy",
    "price": 499,
    "discountPrice": 399,
    "stock": 100,
    "bestSeller": true,
    "newArrival": false,
    "sale": true,
    "offer": true,
    "rating": 4.8,
    "reviewCount": 520,
    "availability": true,
    "createdDate": "2026-10-01T00:00:00Z",
    "images": ["img1.jpg"],
    "tags": ["toy"]
  }
]

GET /api/services/products
GET /api/services/products?type=bestseller
GET /api/services/products?type=newarrival
GET /api/services/products?type=sale
GET /api/services/products?type=offer
GET /api/services/products?category=Toys
GET /api/services/products?category=Toys&minPrice=500&maxPrice=2000
GET /api/services/products?category=Baby Gear&brand=LittleRide
GET /api/services/products?type=bestseller&category=Baby Gear&minPrice=1000&maxPrice=10000
GET /api/services/products?pageNumber=1&pageSize=20
GET /api/services/products?pageNumber=2&pageSize=20
GET /api/services/products?sortBy=priceasc
GET /api/services/products?sortBy=pricedesc
GET /api/services/products?sortBy=rating
GET /api/services/products?type=bestseller&category=Baby Gear&brand=LittleRide&minPrice=5000&maxPrice=10000&sortBy=rating&pageNumber=1&pageSize=12

POST   /api/services/user
GET    /api/services/user/{userId}

POST   /api/services/cart/add
PUT    /api/services/cart/update
DELETE /api/services/cart/remove
GET    /api/services/cart/{userId}

POST   /api/services/wishlist/add
DELETE /api/services/wishlist/remove
GET    /api/services/wishlist/{userId}

POST   /api/services/address
PUT    /api/services/address/{addressId}
DELETE /api/services/address/{addressId}
GET    /api/services/address/{userId}

POST   /api/services/coupon/validate

GET    /api/services/categories
POST   /api/services/categories
PUT    /api/services/categories/{id}
DELETE /api/services/categories/{id}