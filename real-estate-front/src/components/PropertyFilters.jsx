import React, { useState } from "react";
const PropertyFilters = ({ onFilterChange }) => {
const [filters, setFilters] = useState({});
const handleChange = (e) => {
const { name, value } = e.target;
const newFilters = { ...filters, [name]: value };
setFilters(newFilters);
onFilterChange(newFilters);
};
return (
<div className="flex flex-wrap gap-4 mb-4">
   <input
      name="name"
      placeholder="Search by name"
      className="border p-2 rounded"
      onChange={handleChange}
      />
   <input
      name="address"
      placeholder="Search by address"
      className="border p-2 rounded"
      onChange={handleChange}
      />
   <input
      name="minPrice"
      placeholder="Min Price"
      type="number"
      className="border p-2 rounded"
      onChange={handleChange}
      />
   <input
      name="maxPrice"
      placeholder="Max Price"
      type="number"
      className="border p-2 rounded"
      onChange={handleChange}
      />
</div>
);
};
export default PropertyFilters;