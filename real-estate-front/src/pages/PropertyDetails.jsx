import React, { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getPropertyById } from "../services/api";
const PropertyDetails = () => {
const { id } = useParams();
const [property, setProperty] = useState(null);
useEffect(() => {
const fetchProperty = async () => {
try {
const data = await getPropertyById(id);
setProperty(data);
} catch (err) {
console.error("Error fetching property details:", err);
}
};
fetchProperty();
}, [id]);
if (!property) return 
<p>Loading...</p>
;
return (
<div className="max-w-4xl mx-auto p-4">
   <h2 className="text-2xl font-semibold mb-2">{property.name}</h2>
   {property.images && property.images.length > 0 && property.images[0].enabled && (
   <img
      src={property.images[0].file}
      alt={property.name}
      className="w-full h-64 object-cover mt-4 rounded"
      />
   )}
   <p className="text-gray-600 mb-2">{property.address}</p>
   <p className="text-green-700 font-bold text-lg">${property.price.toLocaleString()}</p>
</div>
);
};
export default PropertyDetails;