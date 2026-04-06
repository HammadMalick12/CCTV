import React, { useState } from "react";
import { Snackbar, Slide, Alert, AlertTitle } from "@mui/material";

export const withSnackbar = (WrappedComponent) => {
  return (props) => {
    const [open, setOpen] = useState(false);
    const [title, setTitle] = useState("Alert Title");
    const [message, setMessage] = useState("I'm a custom snackbar");
    const [duration, setDuration] = useState(3000);
    const [severity, setSeverity] = useState("success"); // "error" | "warning" | "info" | "success"

    const showMessage = (title, message, severity = "success", duration = 3000) => {
      setTitle(title);
      setMessage(message);
      setSeverity(severity);
      setDuration(duration);
      setOpen(true);
    };

    const handleClose = (_, reason) => {
      if (reason === "clickaway") return;
      setOpen(false);
    };

    return (
      <>
        <WrappedComponent {...props} showMessage={showMessage} />
        <Snackbar
          open={open}
          autoHideDuration={duration}
          onClose={handleClose}
          anchorOrigin={{ vertical: "top", horizontal: "center" }}
          TransitionComponent={Slide}
        >
          <Alert variant="filled" severity={severity} onClose={handleClose}>
            <AlertTitle>{title === "success" ? "Success" : title === "error" ? "Error" : title}</AlertTitle>
            {message && message.split("<br>").map((item, key) => (
              <span key={key}>
                {item} <br />
              </span>
            ))}
          </Alert>
        </Snackbar>
      </>
    );
  };
};
