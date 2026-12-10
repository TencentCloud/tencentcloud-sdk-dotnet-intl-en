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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CloudFunctionItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cloud function name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Function status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// Cloud function type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionType")]
        public string FunctionType{ get; set; }

        /// <summary>
        /// Resource tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTag")]
        public string InstanceTag{ get; set; }

        /// <summary>
        /// Namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Custom domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// Instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Tenant ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }

        /// <summary>
        /// Displayed content of function status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatusDisplay")]
        public string InstanceStatusDisplay{ get; set; }

        /// <summary>
        /// Core asset tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreAssetFlag")]
        public string CoreAssetFlag{ get; set; }

        /// <summary>
        /// Public network access URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicURL")]
        public string PublicURL{ get; set; }

        /// <summary>
        /// VPC access URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateURL")]
        public string PrivateURL{ get; set; }

        /// <summary>
        /// Account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountInfo")]
        public string AccountInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "FunctionType", this.FunctionType);
            this.SetParamSimple(map, prefix + "InstanceTag", this.InstanceTag);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "InstanceStatusDisplay", this.InstanceStatusDisplay);
            this.SetParamSimple(map, prefix + "CoreAssetFlag", this.CoreAssetFlag);
            this.SetParamSimple(map, prefix + "PublicURL", this.PublicURL);
            this.SetParamSimple(map, prefix + "PrivateURL", this.PrivateURL);
            this.SetParamSimple(map, prefix + "AccountInfo", this.AccountInfo);
        }
    }
}

