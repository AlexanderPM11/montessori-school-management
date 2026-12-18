import { ApiResponse } from "../../interfaces/ApiResponse";
import BaseApi from "../BaseApi";

class DemoDataService {
    static async Populate(): Promise<ApiResponse<string>> {
        try {
            const response = await BaseApi.postAsync("/DemoData/Populate", {});
            return {
                data: response.data?.data ?? "",
                result: response.data?.result ?? false,
                message:
                    response.data?.messages?.[0] ??
                    "Datos de ejemplo cargados correctamente.",
            };
        } catch (error: any) {
            console.log(error);
            return {
                data: "",
                result: false,
                message:
                    error?.response?.data?.messages?.[0] ||
                    "Error al cargar los datos de ejemplo.",
            };
        }
    }
}

export default DemoDataService;
