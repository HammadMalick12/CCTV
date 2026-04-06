import { GetUserInfo } from "./GetUserInfo";
import axios from 'axios';

//function PostDataAPI(methodName, apiData, userInfo, type) {

//    let baseUrl = localStorage.getItem('server_api_url');
//    let token = sessionStorage.getItem('auth_token');
//    if (userInfo == true) {

//        let user_info = JSON.parse(GetUserInfo());

//        if (type == "formData")
//            apiData.append("encUserID", user_info.user.userId); // apiData.append("userInfo", JSON.stringify( user_info.user))
//        else
//            apiData.encUserID = user_info.user.userId;
//    }

//    const headers = {
//        'Content-Type': 'application/json;charset=utf-8',
//        'Authorization': 'Bearer ' + token
//    }

//    return new Promise((resolve, reject) => {
//        axios.post(baseUrl + methodName, apiData, {
//            headers: headers
//        })
//            .then((response) => {
//                resolve(response.data);
//            })
//            .catch((error) => {
//                reject(error);
//            })
//    });
//}

function PostDataAPI(methodName, apiData, userInfo = false, type = "json", isPublic = false) {
    const baseUrl = localStorage.getItem("server_api_url");
    const token = sessionStorage.getItem("auth_token");

    // ── 1. Inject encUserID if needed ─
    if (userInfo) {
        const { user } = JSON.parse(GetUserInfo());
        if (type === "formData") {
            apiData.append("encUserID", user.userId);
        } else {
            apiData = { ...apiData, encUserID: user.userId };
        }
    }

    // ── 2. Build headers ─
    let headers = {};
    if (!isPublic) {
        headers = type === "formData"
            ? { Authorization: `Bearer ${token}` }
            : {
                "Content-Type": "application/json;charset=utf-8",
                Authorization: `Bearer ${token}`,
            };
    } else if (type !== "formData") {
        headers = { "Content-Type": "application/json;charset=utf-8" };
    }

    // ── 3. Axios POST ─
    return axios
        .post(baseUrl + methodName, apiData, { headers })
        .then((r) => r.data)
        .catch((err) => Promise.reject(err));
}



function PutDataAPI(methodName, apiData, userInfo, type) {

    //let baseUrl = configData.default.ApiUrl;
    let baseUrl = localStorage.getItem('server_api_url');
    let token = sessionStorage.getItem('auth_token');

    if (userInfo == true) {

        let user_info = JSON.parse(GetUserInfo());

        if (type == "formData")
            apiData.append("encUserID", user_info.user.userId); // apiData.append("userInfo", JSON.stringify( user_info.user))
        else
            apiData.encUserID = user_info.user.userId;
    }

    const headers = {
        'Content-Type': 'application/json;charset=utf-8',
        'Authorization': 'Bearer ' + token
    }

    return new Promise((resolve, reject) => {
        axios.put(baseUrl + methodName, apiData, {
            headers: headers
        })
            .then((response) => {
                resolve(response.data);
            })
            .catch((error) => {
                reject(error);
            })
    });
}

function DeleteDataAPI(methodName, apiData, userInfo, type) {

    //let baseUrl = configData.default.ApiUrl;
    let baseUrl = localStorage.getItem('server_api_url');
    let token = sessionStorage.getItem('auth_token');

    if (userInfo == true) {

        let user_info = JSON.parse(GetUserInfo());
        if (type == "formData")
            apiData.append("encUserID", user_info.user.userId); // apiData.append("userInfo", JSON.stringify( user_info.user))
        else
            apiData.encUserID = user_info.user.userId;
    }

    const headers = {
        'Content-Type': 'application/json;charset=utf-8',
        'Authorization': 'Bearer ' + token
    }

    return new Promise((resolve, reject) => {
        axios.delete(baseUrl + methodName, { data: apiData }, {
            headers: headers
        })
            .then((response) => {
                resolve(response.data);
            })
            .catch((error) => {
                reject(error);
            })
    });
}

function GetDataAPI(methodName, apiParams) {

    //let baseUrl = configData.default.ApiUrl;
    let baseUrl = localStorage.getItem('server_api_url');
    let token = sessionStorage.getItem('auth_token');
    const headers = {
        'Content-Type': 'application/json;charset=utf-8',
        'Authorization': 'Bearer ' + token
    }

    return new Promise((resolve, reject) => {
        let url = baseUrl + methodName;
        if (apiParams != null && apiParams != '')
            url += "?" + apiParams
        axios.get(url, {
            headers: headers
        })
            .then((response) => {
                resolve(response.data);
            })
            .catch((error) => {
                reject(error);
            })
    });
}

export { PostDataAPI, GetDataAPI, DeleteDataAPI, PutDataAPI };