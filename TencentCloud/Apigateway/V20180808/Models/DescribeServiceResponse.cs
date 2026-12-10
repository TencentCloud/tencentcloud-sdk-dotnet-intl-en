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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class DescribeServiceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique service ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// Service environment list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableEnvironments")]
        public string[] AvailableEnvironments{ get; set; }

        /// <summary>
        /// Service name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// Service description.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceDesc")]
        public string ServiceDesc{ get; set; }

        /// <summary>
        /// Protocol supported by service. Valid values: http, https, http&https.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Service creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// Service modification time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// Network type list. INNER: private network access; OUTER: public network access.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetTypes")]
        public string[] NetTypes{ get; set; }

        /// <summary>
        /// Subdomain name for private network access.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternalSubDomain")]
        public string InternalSubDomain{ get; set; }

        /// <summary>
        /// Subdomain name for public network access.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OuterSubDomain")]
        public string OuterSubDomain{ get; set; }

        /// <summary>
        /// Service port number for HTTP access over private network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerHttpPort")]
        public long? InnerHttpPort{ get; set; }

        /// <summary>
        /// Port number for HTTPS access over private network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerHttpsPort")]
        public long? InnerHttpsPort{ get; set; }

        /// <summary>
        /// Total number of APIs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiTotalCount")]
        public long? ApiTotalCount{ get; set; }

        /// <summary>
        /// API list.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiIdStatusSet")]
        public ApiIdStatus[] ApiIdStatusSet{ get; set; }

        /// <summary>
        /// Total number of usage plans.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsagePlanTotalCount")]
        public long? UsagePlanTotalCount{ get; set; }

        /// <summary>
        /// Usage plan array.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsagePlanList")]
        public UsagePlan[] UsagePlanList{ get; set; }

        /// <summary>
        /// IP version.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpVersion")]
        public string IpVersion{ get; set; }

        /// <summary>
        /// Service user type.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public string UserType{ get; set; }

        /// <summary>
        /// Reserved field.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetId")]
        public long? SetId{ get; set; }

        /// <summary>
        /// Tags bound to a service.
        /// Note: this field may return null, indicating that no valid values found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// Dedicated instance ID
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Dedicated instance name
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Cluster type
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetType")]
        public string SetType{ get; set; }

        /// <summary>
        /// Cluster type for service deployment
        /// Note: this field may return null, indicating that no valid values found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentType")]
        public string DeploymentType{ get; set; }

        /// <summary>
        /// Whether the service if for special usage. Valid values: `DEFAULT` (general usage), `HTTP_DNS`.
        /// Note: This field may return `NULL`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialUse")]
        public string SpecialUse{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqVpcId")]
        public string UniqVpcId{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamArraySimple(map, prefix + "AvailableEnvironments.", this.AvailableEnvironments);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceDesc", this.ServiceDesc);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamArraySimple(map, prefix + "NetTypes.", this.NetTypes);
            this.SetParamSimple(map, prefix + "InternalSubDomain", this.InternalSubDomain);
            this.SetParamSimple(map, prefix + "OuterSubDomain", this.OuterSubDomain);
            this.SetParamSimple(map, prefix + "InnerHttpPort", this.InnerHttpPort);
            this.SetParamSimple(map, prefix + "InnerHttpsPort", this.InnerHttpsPort);
            this.SetParamSimple(map, prefix + "ApiTotalCount", this.ApiTotalCount);
            this.SetParamArrayObj(map, prefix + "ApiIdStatusSet.", this.ApiIdStatusSet);
            this.SetParamSimple(map, prefix + "UsagePlanTotalCount", this.UsagePlanTotalCount);
            this.SetParamArrayObj(map, prefix + "UsagePlanList.", this.UsagePlanList);
            this.SetParamSimple(map, prefix + "IpVersion", this.IpVersion);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
            this.SetParamSimple(map, prefix + "SetId", this.SetId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "SetType", this.SetType);
            this.SetParamSimple(map, prefix + "DeploymentType", this.DeploymentType);
            this.SetParamSimple(map, prefix + "SpecialUse", this.SpecialUse);
            this.SetParamSimple(map, prefix + "UniqVpcId", this.UniqVpcId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

