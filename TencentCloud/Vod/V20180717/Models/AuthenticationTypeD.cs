/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AuthenticationTypeD : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Key used for signature calculation.
        /// Only allow upper- and lower-case letters and digits, with a length of 6–32 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }

        /// <summary>
        /// Signature expiration time setting;
        /// In seconds. Maximum settable value: 630720000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }

        /// <summary>
        /// List of filename extensions for authentication/no authentication settings;
        /// If it contains the character *, it indicates all files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileExtensions")]
        public string[] FileExtensions{ get; set; }

        /// <summary>
        /// whitelist: allowlist, means to authenticate all types except those in the FileExtensions list;
        /// blacklist: blocklist, means authentication is only applicable to the types in FileExtensions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterType")]
        public string FilterType{ get; set; }

        /// <summary>
        /// Signature parameter name settings;
        /// Only allow upper- and lower-case letters, digits, or underscores, with a length of 1–100 characters. It cannot start with a digit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignParam")]
        public string SignParam{ get; set; }

        /// <summary>
        /// Timestamp parameter name settings;
        /// Only allow upper- and lower-case letters, digits, or underscores, with a length of 1–100 characters. It cannot start with a digit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeParam")]
        public string TimeParam{ get; set; }

        /// <summary>
        /// Timestamp base settings:
        /// <li>dec: decimal</li>
        /// <li>hex: hexadecimal</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeFormat")]
        public string TimeFormat{ get; set; }

        /// <summary>
        /// Secondary key for signature calculation.
        /// Only allow upper- and lower-case letters and digits, with a length of 6–32 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSecretKey")]
        public string BackupSecretKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamArraySimple(map, prefix + "FileExtensions.", this.FileExtensions);
            this.SetParamSimple(map, prefix + "FilterType", this.FilterType);
            this.SetParamSimple(map, prefix + "SignParam", this.SignParam);
            this.SetParamSimple(map, prefix + "TimeParam", this.TimeParam);
            this.SetParamSimple(map, prefix + "TimeFormat", this.TimeFormat);
            this.SetParamSimple(map, prefix + "BackupSecretKey", this.BackupSecretKey);
        }
    }
}

