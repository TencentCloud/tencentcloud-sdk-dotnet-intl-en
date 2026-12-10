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

    public class DescribeApplicationSensitiveAPIListData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>APIID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIId")]
        public string APIId{ get; set; }

        /// <summary>
        /// <p>API name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIName")]
        public string APIName{ get; set; }

        /// <summary>
        /// <p>API method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIMethod")]
        public string APIMethod{ get; set; }

        /// <summary>
        /// <p>API description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIDesc")]
        public string APIDesc{ get; set; }

        /// <summary>
        /// <p>Creator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUser")]
        public string CreateUser{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Last modifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUser")]
        public string UpdateUser{ get; set; }

        /// <summary>
        /// <p>Last modified time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Superapp ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// <p>Superapp name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// <p>Team ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// <p>Team name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamName")]
        public string TeamName{ get; set; }

        /// <summary>
        /// <p>Superapp icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationLogo")]
        public string ApplicationLogo{ get; set; }

        /// <summary>
        /// <p>API type. Valid values: 1: System; 2: Custom.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIType")]
        public long? APIType{ get; set; }

        /// <summary>
        /// <p>API status. Valid values: 0: Public; 1: Restricted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>Applicable scope: Valid values: 0: Mini program; 1: Mini game; 100: Both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseScope")]
        public long? UseScope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "APIId", this.APIId);
            this.SetParamSimple(map, prefix + "APIName", this.APIName);
            this.SetParamSimple(map, prefix + "APIMethod", this.APIMethod);
            this.SetParamSimple(map, prefix + "APIDesc", this.APIDesc);
            this.SetParamSimple(map, prefix + "CreateUser", this.CreateUser);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateUser", this.UpdateUser);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamSimple(map, prefix + "TeamName", this.TeamName);
            this.SetParamSimple(map, prefix + "ApplicationLogo", this.ApplicationLogo);
            this.SetParamSimple(map, prefix + "APIType", this.APIType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "UseScope", this.UseScope);
        }
    }
}

