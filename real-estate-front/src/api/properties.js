import axios from "axios";

const API_BASE = "https://localhost:7179/api/";

export const getProperties = async (filters = {}) => {
  const params = new URLSearchParams(filters).toString();
  const res = await axios.get(`${API_BASE}properties/filter?${params}`);
  return res.data;
};

export const getPropertyById = async (id) => {
  const res = await axios.get(`${API_BASE}properties/${id}`);
  return res.data;
};
