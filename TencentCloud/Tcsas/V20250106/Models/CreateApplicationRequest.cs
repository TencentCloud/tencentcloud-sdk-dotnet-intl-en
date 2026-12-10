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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class CreateApplicationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Superapp name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// Superapp logo URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Logo")]
        public string Logo{ get; set; }

        /// <summary>
        /// Platform ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// Team ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// Superapp introduction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Intro")]
        public string Intro{ get; set; }

        /// <summary>
        /// Superapp type. Valid values: 1: Test; 2: Production.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationType")]
        [System.Obsolete]
        public long? ApplicationType{ get; set; }

        /// <summary>
        /// Android app package name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidAppKey")]
        [System.Obsolete]
        public string AndroidAppKey{ get; set; }

        /// <summary>
        /// iOS app bundle ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IosAppKey")]
        [System.Obsolete]
        public string IosAppKey{ get; set; }

        /// <summary>
        /// Remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        [System.Obsolete]
        public string Remark{ get; set; }

        /// <summary>
        /// Scheme.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scheme")]
        public string Scheme{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "Logo", this.Logo);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamSimple(map, prefix + "Intro", this.Intro);
            this.SetParamSimple(map, prefix + "ApplicationType", this.ApplicationType);
            this.SetParamSimple(map, prefix + "AndroidAppKey", this.AndroidAppKey);
            this.SetParamSimple(map, prefix + "IosAppKey", this.IosAppKey);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "Scheme", this.Scheme);
        }
    }
}

