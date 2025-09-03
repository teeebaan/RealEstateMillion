import React from "react";
import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import PropertiesList from "./pages/PropertiesList";
import PropertyDetails from "./pages/PropertyDetails";

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<PropertiesList />} />
        <Route path="/property/:id" element={<PropertyDetails />} />
      </Routes>
    </Router>
  );
}

export default App;
