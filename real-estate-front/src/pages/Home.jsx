import { useEffect, useState } from "react";
import { getProperties } from "../services/api";
import PropertyCard from "../components/PropertyCard";
import PropertyFilters from "../components/PropertyFilters";
export default function Home() {
const [properties, setProperties] = useState([]);
const fetchData = async (filters = {}) => {
const data = await getProperties(filters);
setProperties(data);
};
useEffect(() => {
fetchData();
}, []);
return (
<div className="p-6 max-w-6xl mx-auto">
   <h1 className="text-3xl font-bold mb-4">MILLION's Properties </h1>
   <PropertyFilters onFilter={fetchData} />
   <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-4">
      {properties.map((p) => (
      <PropertyCard key={p.id} property={p} onClick={() =>
      alert(`Ir a detalle de ${p.id}`)} />
      ))}
   </div>
</div>
);
}