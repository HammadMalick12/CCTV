export function GetUserInfo(methodName, apiParams) {
    return sessionStorage.getItem('user_info');

}

export function GetUserRightPermissions(methodName, apiParams) {
    return sessionStorage.getItem('user_permissions');

}