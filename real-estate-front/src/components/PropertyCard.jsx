import React from "react";
import { Link } from "react-router-dom";
const PropertyCard = ({ property }) => {
return (
<div className="border rounded shadow-md overflow-hidden">
   <img src={property.firstImageUrl || "/no-image.png"} alt={property.name} className="w-full h-48 object-cover" />
   <div className="p-4">
      <h3 className="text-xl font-semibold mb-1">{property.name}</h3>
      <p className="text-sm text-gray-500 mb-2">{property.address}</p>
      <p className="text-green-600 font-bold mb-3">${property.price.toLocaleString()}</p>
      <Link to={`/property/${property.id}`} className="inline-block bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600" >
      View Details
      </Link>
   </div>
</div>
);
};
export default PropertyCard;