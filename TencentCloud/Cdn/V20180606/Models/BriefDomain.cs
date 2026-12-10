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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class BriefDomain : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Domain name ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Tencent Cloud account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Acceleration domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// CNAME address of domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cname")]
        public string Cname{ get; set; }

        /// <summary>
        /// Acceleration service status
        /// `rejected`: The domain name is rejected due to expiration/deregistration of its ICP filing
        /// `processing`: Deploying
        /// `closing`: Disabling
        /// `online`: Enabled
        /// `offline`: Disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Project ID, which can be viewed on the Tencent Cloud project management page
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// Domain name service type
        /// `web`: Static acceleration
        /// `download`: Download acceleration
        /// `media`: Streaming media VOD acceleration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// Domain name creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Domain name update time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Origin server configuration details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Origin")]
        public Origin Origin{ get; set; }

        /// <summary>
        /// Domain name block status
        /// `normal`: Normal
        /// `overdue`: The domain name has been disabled due to account arrears. The acceleration service can be resumed after the account is topped up.
        /// `malicious`: The acceleration service has been forcibly disabled due to detection of malicious behavior.
        /// `ddos`: The acceleration service has been disabled due to large-scale DDoS attacks to the domain name
        /// `idle`: No operations or data has been detected for more than 90 days. The domain name is determined to be inactive which automatically disables the acceleration service. You can restart the service.
        /// `unlicensed`: The acceleration service has been automatically disabled as the domain name has no ICP filing or its ICP filing is deregistered. Service can be resumed after an ICP filing is obtained.
        /// `capping`: The configured upper limit for bandwidth has been reached.
        /// `readonly`: The domain name has a special configuration and has been locked.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disable")]
        public string Disable{ get; set; }

        /// <summary>
        /// Acceleration region
        /// `mainland`: Acceleration inside the Chinese mainland
        /// `overseas`: Acceleration outside the Chinese mainland
        /// `global`: Acceleration over the globe
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// Domain name lock status
        /// `normal`: Not locked
        /// `mainland`: Locked in the Chinese mainland
        /// overseas: Locked outside the Chinese mainland
        /// global: Locked globally
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Readonly")]
        public string Readonly{ get; set; }

        /// <summary>
        /// Product of the domain name, either `cdn` or `ecdn`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// Primary domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentHost")]
        public string ParentHost{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Cname", this.Cname);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamObj(map, prefix + "Origin.", this.Origin);
            this.SetParamSimple(map, prefix + "Disable", this.Disable);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "Readonly", this.Readonly);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ParentHost", this.ParentHost);
        }
    }
}

