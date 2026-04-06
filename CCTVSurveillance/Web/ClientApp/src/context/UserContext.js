import React from "react";
import { PostDataAPI } from '../services/APIService';
import { GetUserInfo } from '../services/GetUserInfo';
import { v4 as uuidv4 } from 'uuid';
import { Link, useNavigate } from "react-router-dom";
var UserStateContext = React.createContext();
var UserDispatchContext = React.createContext();

function userReducer(state, action) {
    switch (action.type) {
        case "LOGIN_SUCCESS":
            return {
                ...state,
                isAuthenticated: true
            };
        case "SIGN_OUT_SUCCESS":
            return {
                ...state,
                isAuthenticated: false
            };
        case "SET_LOGIN_USER": {
            return {
                ...state,
                currentUser: action.payload
            };
        }
        case "SET_LOGOUT_USER": {
            return {
                ...state,
                currentUser: null
            };
        }
        default: {
            throw new Error(`Unhandled action type: ${action.type}`);
        }
    }
}

const INITIAL_STATE = {
    currentUser: null,
    isAuthenticated: !!sessionStorage.getItem("auth_token")
};

function UserProvider({ children }) {

    var [state, dispatch] = React.useReducer(userReducer, INITIAL_STATE);

    return (
        <UserStateContext.Provider value={state}>
            <UserDispatchContext.Provider value={dispatch}>
                {children}
            </UserDispatchContext.Provider>
        </UserStateContext.Provider>
    );
}

function useUserState() {
    var context = React.useContext(UserStateContext);
    if (context === undefined) {
        throw new Error("useUserState must be used within a User");
    }
    return context;
}

function useUserDispatch() {
    var context = React.useContext(UserDispatchContext);
    if (context === undefined) {
        throw new Error("useUserDispatch must be used within a User");
    }
    return context;
}

// ###########################################################

async function loginUser(dispatch, emailaddress, password,userType, navigate, setIsLoading, setError, setReturnMessage) {

    const setUser = user => ({
        type: 'SET_LOGIN_USER',
        payload: user
    });
    setError(false);
    setIsLoading(true);

    let attempt_count = JSON.parse(sessionStorage.getItem('login_attempts'));
    let login_attempts_email = sessionStorage.getItem('login_attempts_email');
    setError(false);
    setIsLoading(true);
    let loginAttemptCount = 0;
    if (attempt_count && attempt_count > 0 && login_attempts_email != emailaddress) {
        sessionStorage.setItem('login_attempts', 0)
    }

    if (!!emailaddress && !!password) {
        if (attempt_count == null) {
            sessionStorage.setItem('login_attempts', 1)
            sessionStorage.setItem('login_attempts_email', emailaddress)
            loginAttemptCount = 1;
        }
        else {
            let count = parseInt(JSON.parse(sessionStorage.getItem('login_attempts')));
            loginAttemptCount = count
        }
        let data = {
            EmailAddress: emailaddress,
            Password: password,
            UserType: userType,
            LoginAttemptsCount: loginAttemptCount
        };
        var response = await PostDataAPI('auth/authenticate', data);
        if (response.success) {
         
            setError(null)
            setIsLoading(false)
            let baseUrl = localStorage.getItem('server_api_url');
            sessionStorage.clear();
            localStorage.setItem('server_api_url', baseUrl)
            sessionStorage.setItem('signalRConnectionId', uuidv4());
            sessionStorage.setItem('auth_token', response.data.authToken)

            sessionStorage.setItem('user_info', JSON.stringify(response.data))
            sessionStorage.setItem('user_permissions', JSON.stringify(response.data.user.rolePermissions))

            sessionStorage.removeItem("login_attempts")

            //SetMaxFileSize();
            //For login
            dispatch({ type: 'LOGIN_SUCCESS' });
            //For Data
            dispatch(setUser(response.data));
            // Navigate to the landing page based on role permissions
            const targetRoute = response.data.user.rolePermissions?.landingPagePath || "/surveillance/dashboard";
            navigate(targetRoute);
            
        }
        else {
            sessionStorage.setItem('login_attempts', parseInt(loginAttemptCount) + 1);
            setError(true);
            setIsLoading(false);
            setReturnMessage(response.message);
        }

    } else {
        sessionStorage.setItem('login_attempts', parseInt(loginAttemptCount) + 1);
        setError(true);
        setIsLoading(false);
        setReturnMessage(response.message);
    }

}


async function validateToken(token, setIsAuthToken, setError, setIsValidToken) {
    setError(false)
    setIsAuthToken(true);
    if (!!token) {
        let data = {
            Token: token
        };
        var response = await PostDataAPI('auth/validateResetToken', data);
        if (response.success) {
            setIsAuthToken(true);
            setIsValidToken(true);
        }
        else {
            setError(true)
            setIsValidToken(false);
            setIsAuthToken(true);
        }

    } else {
        setError(true)
        setIsValidToken(false);
        setIsAuthToken(true);
    }
}

function signOut(dispatch, navigate) {
    updateLogoutSessionLog();
    localStorage.removeItem("id_token");
    sessionStorage.clear();
    dispatch({ type: "SET_LOGOUT_USER" });
    dispatch({ type: "SIGN_OUT_SUCCESS" });
    navigate("/");
}
function updateLogoutSessionLog() {

    let user_info = JSON.parse(GetUserInfo());
    let data = {
        userId: user_info.user.userId
    }
    PostDataAPI("auth/logoutUser", data,true).then((result) => {
        if (result.success) {

        }
    });
}

// ###########################################################

export { UserProvider, useUserState, useUserDispatch, loginUser, validateToken, signOut };