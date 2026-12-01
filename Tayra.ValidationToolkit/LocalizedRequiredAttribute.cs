// SPDX-FileCopyrightText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Windows.ApplicationModel.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Tayra.ValidationToolkit
{
    public class LocalizedRequiredAttribute : RequiredAttribute
    {
        /// <inheritdoc />
        public new Type? ErrorMessageResourceType { get; protected set; }

        /// <summary>
        /// The message URI to the resource file.
        /// </summary>
        /// <value>The URI to the resource file.</value>
        public string? ErrorMessageResourceUri { get; set; }

        /// <inheritdoc />
        public new string ErrorMessageString
        {
            get
            {
                if (!string.IsNullOrEmpty(ErrorMessage))
                    return ErrorMessage;
                if (string.IsNullOrEmpty(ErrorMessageResourceUri))
                    throw new InvalidOperationException("Cannot make `ErrorMessageResourceUri` left null.");
                ResourceLoader resourceLoader = new(ResourceLoader.GetDefaultResourceFilePath(), ErrorMessageResourceUri);
                if (string.IsNullOrEmpty(ErrorMessageResourceName))
                    throw new InvalidOperationException("Cannot leave `ErrorMessageResourceName` null or empty");
                return resourceLoader.GetString(ErrorMessageResourceName);
            }
        }
    }
}
