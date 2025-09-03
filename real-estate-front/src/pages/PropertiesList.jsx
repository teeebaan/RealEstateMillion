import React, { useEffect, useState, useCallback } from "react";
import { getProperties } from "../api/properties";
function PropertiesList() {
const [properties, setProperties] = useState([]);
const [filters, setFilters] = useState({ name: "", address: "", minPrice: "", maxPrice: "" });
const fetchData = useCallback(async () => {
try {
const result = await getProperties(filters);
setProperties(result);
} catch (error) {
console.error("Error loading properties:", error);
}
}, [filters]); 
useEffect(() => {
fetchData();
}, [fetchData]);
const handleChange = (e) => {
setFilters({ ...filters, [e.target.name]: e.target.value });
};
const handleSearch = () => {
fetchData();
};
return (

<div className="p-4">
   <title>MILLION'S PROPERTIES</title>
   <h1 className="text-2xl font-bold mb-4">Million's Properties</h1>
   <div className="grid grid-cols-1 md:grid-cols-4 gap-4 mb-4">
      <input type="text" name="name" placeholder="Name" onChange={handleChange} className="p-2 border" />
      <input type="text" name="address" placeholder="Address" onChange={handleChange} className="p-2 border" />
      <input type="number" name="minPrice" placeholder="Min Price" onChange={handleChange} className="p-2 border" />
      <input type="number" name="maxPrice" placeholder="Max Price" onChange={handleChange} className="p-2 border" />
   </div>
   <div className="mt-6 grid gap-4 grid-cols-1 sm:grid-cols-2 lg:grid-cols-3">
      {properties.map((prop) => (
      <div key={prop.id} className="border rounded p-4 shadow">
         <h2 className="text-lg font-bold">{prop.name}</h2>
         <p>{prop.address}</p>
         <p><strong>${prop.price.toLocaleString()}</strong></p>
         {prop.firstImageUrl && <img src={prop.firstImageUrl} alt={prop.name} className="w-full h-48 object-cover mt-2" />}
         <a href={`/property/${prop.id}`} className="text-blue-500 underline block mt-2">Show Details</a>
      </div>
      ))}
   </div>
</div>
);
}
export default PropertiesList;