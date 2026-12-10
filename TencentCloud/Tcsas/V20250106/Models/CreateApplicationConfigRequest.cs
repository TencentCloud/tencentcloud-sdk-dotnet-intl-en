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

    public class CreateApplicationConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Superapp ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// Platform ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// Superapp type. Valid values: 1: Test; 2: Production.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationType")]
        public long? ApplicationType{ get; set; }

        /// <summary>
        /// Superapp operating system type. Valid values: 2: Android; 3: iOS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationPlatformType")]
        public long? ApplicationPlatformType{ get; set; }

        /// <summary>
        /// Package name. Corresponds to the package name on Android and the bundle ID on iOS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppKey")]
        public string AppKey{ get; set; }

        /// <summary>
        /// Superapp URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppURL")]
        public string AppURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "ApplicationType", this.ApplicationType);
            this.SetParamSimple(map, prefix + "ApplicationPlatformType", this.ApplicationPlatformType);
            this.SetParamSimple(map, prefix + "AppKey", this.AppKey);
            this.SetParamSimple(map, prefix + "AppURL", this.AppURL);
        }
    }
}

