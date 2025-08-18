# REMS Frontend - Real Estate Management System

This is the frontend application for the Real Estate Management System (REMS) built with Angular 15, Bootstrap 5, and OpenLayers.

## Features

### Core Functionality
- **User Authentication**: Secure login with JWT tokens
- **Role-Based Access Control**: Admin and User roles with different permissions
- **Property Management**: CRUD operations for real estate properties
- **Interactive Maps**: OpenLayers integration for property visualization
- **Spatial Analysis**: Intersection and union operations on geometric shapes
- **Data Import/Export**: Excel and PDF support
- **Image Upload**: Property image management
- **User Management**: Admin-only user administration
- **System Logging**: Comprehensive activity tracking

### Technical Features
- **Responsive Design**: Bootstrap 5 for mobile-first design
- **Reactive Forms**: Angular Reactive Forms with validation
- **HTTP Interceptors**: Automatic JWT token handling
- **Route Guards**: Authentication and authorization protection
- **Pagination**: Server-side pagination for large datasets
- **Real-time Filtering**: Dynamic data filtering and search
- **Modal Dialogs**: Bootstrap modals for CRUD operations

## Prerequisites

- Node.js (v16 or higher)
- Angular CLI (v15)
- npm or yarn

## Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd REMS-Project/Frontend/REMS-Frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Configure backend URL**
   Update the API URLs in the service files:
   - `src/app/services/auth.service.ts`
   - `src/app/services/property.service.ts`
   - `src/app/services/user.service.ts`
   - `src/app/services/log.service.ts`
   - `src/app/services/geometry.service.ts`

   Change the `apiUrl` from `https://localhost:7001/api` to your actual backend URL.

## Development Server

Run the development server:

```bash
ng serve
```

Navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

## Build

Build the project for production:

```bash
ng build
```

The build artifacts will be stored in the `dist/` directory.

## Project Structure

```
src/
├── app/
│   ├── components/          # Reusable UI components
│   │   ├── confirm-modal/   # Confirmation dialogs
│   │   ├── image-upload-modal/ # Image upload component
│   │   ├── navbar/          # Navigation bar
│   │   └── property-modal/  # Property CRUD modal
│   ├── guards/              # Route protection
│   │   ├── auth.guard.ts    # Authentication guard
│   │   └── admin.guard.ts   # Admin role guard
│   ├── interceptors/        # HTTP interceptors
│   │   └── auth.interceptor.ts # JWT token interceptor
│   ├── models/              # Data models and interfaces
│   │   ├── user.model.ts    # User data model
│   │   ├── property.model.ts # Property data model
│   │   ├── log.model.ts     # Log data model
│   │   └── geometry.model.ts # Spatial data model
│   ├── pages/               # Main application pages
│   │   ├── login/           # Login page
│   │   ├── properties/      # Property management
│   │   ├── users/           # User management (Admin)
│   │   ├── logs/            # System logs (Admin)
│   │   ├── area-analysis/   # Spatial analysis
│   │   └── import/          # Excel import
│   ├── services/            # Business logic and API calls
│   │   ├── auth.service.ts  # Authentication service
│   │   ├── property.service.ts # Property operations
│   │   ├── user.service.ts  # User management
│   │   ├── log.service.ts   # Log operations
│   │   └── geometry.service.ts # Spatial operations
│   ├── app.component.ts     # Main application component
│   ├── app.module.ts        # Application module
│   └── app-routing.module.ts # Application routing
├── assets/                  # Static assets
├── styles.css              # Global styles
└── index.html              # Main HTML file
```

## Key Components

### Authentication System
- JWT-based authentication
- Route guards for protected pages
- Automatic token refresh
- Role-based access control

### Property Management
- Interactive map integration with OpenLayers
- Coordinate-based property boundaries
- Image upload support
- Bulk import from Excel
- Export to Excel and PDF

### Spatial Analysis
- Manual drawing of geometric shapes
- Intersection and union operations
- Surface area calculations
- Visual result display on maps

### User Management (Admin Only)
- Create, update, and delete users
- Role assignment
- Password management
- User activity monitoring

### System Logging (Admin Only)
- Comprehensive activity tracking
- Filtering and search capabilities
- Export functionality
- IP address tracking

## API Integration

The frontend communicates with the backend through RESTful APIs. All requests include JWT authentication headers and follow REST principles.

### Endpoints
- `/api/auth/login` - User authentication
- `/api/properties` - Property CRUD operations
- `/api/users` - User management
- `/api/logs` - System logs
- `/api/geometry` - Spatial operations

## Styling and UI

- **Bootstrap 5**: Responsive grid system and components
- **Bootstrap Icons**: Icon library for consistent UI
- **Custom CSS**: Application-specific styling
- **Responsive Design**: Mobile-first approach

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Development Guidelines

### Code Style
- Follow Angular style guide
- Use TypeScript strict mode
- Implement proper error handling
- Add comprehensive comments

### Component Design
- Single responsibility principle
- Reusable components
- Proper input/output decorators
- Lifecycle hook management

### Service Architecture
- Separation of concerns
- Dependency injection
- Observable patterns
- Error handling

## Testing

Run the unit tests:

```bash
ng test
```

## Troubleshooting

### Common Issues

1. **CORS Errors**: Ensure backend allows requests from frontend origin
2. **JWT Token Issues**: Check token expiration and refresh logic
3. **Map Loading**: Verify OpenLayers library is properly loaded
4. **API Connection**: Confirm backend URL configuration

### Performance Optimization

- Lazy loading of components
- OnPush change detection strategy
- Virtual scrolling for large lists
- Image optimization and compression

## Deployment

### Production Build
```bash
ng build --configuration production
```

### Environment Configuration
Create environment files for different deployment stages:
- `environment.ts` - Development
- `environment.prod.ts` - Production

## Contributing

1. Follow the established code style
2. Add tests for new features
3. Update documentation
4. Create feature branches
5. Submit pull requests

## License

This project is proprietary software. All rights reserved.

## Support

For technical support, contact the development team or refer to the project documentation.
