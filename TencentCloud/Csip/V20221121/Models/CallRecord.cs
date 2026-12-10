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

    public class CallRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Call record ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallID")]
        public string CallID{ get; set; }

        /// <summary>
        /// Access key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKey")]
        public string AccessKey{ get; set; }

        /// <summary>
        /// Access key remark
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyRemark")]
        public string AccessKeyRemark{ get; set; }

        /// <summary>
        /// Access Key ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyID")]
        public ulong? AccessKeyID{ get; set; }

        /// <summary>
        /// Source IP for calls
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIP")]
        public string SourceIP{ get; set; }

        /// <summary>
        /// Source IP remark of a call
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPRemark")]
        public string SourceIPRemark{ get; set; }

        /// <summary>
        /// Region of the source IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// IP type. 0: within the account (no remark). 1: outside the account (no remark). 2: within the account (remarked). 3: outside the account (remarked)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPType")]
        public long? IPType{ get; set; }

        /// <summary>
        /// Name of the called API
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventName")]
        public string EventName{ get; set; }

        /// <summary>
        /// API call product name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Invocation type
        /// 0: Console invocation
        /// 1:API
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public long? EventType{ get; set; }

        /// <summary>
        /// Type of user. Valid values: `CAMUser`, `root`, `AssumedRole`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public string UserType{ get; set; }

        /// <summary>
        /// User/role name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// Policy List
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicySet")]
        public string[] PolicySet{ get; set; }

        /// <summary>
        /// Call count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallCount")]
        public long? CallCount{ get; set; }

        /// <summary>
        /// Call error code
        /// 0: Successful
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// First call time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstCallTime")]
        public string FirstCallTime{ get; set; }

        /// <summary>
        /// Last call time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCallTime")]
        public string LastCallTime{ get; set; }

        /// <summary>
        /// ID of the associated asset for the IP. If it is an empty string, the IP is not associated with any asset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// IP associated asset name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Aggregation date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// Display status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowStatus")]
        public bool? ShowStatus{ get; set; }

        /// <summary>
        /// Internet service provider.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ISP")]
        public string ISP{ get; set; }

        /// <summary>
        /// List of vpc information outside the account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcInfo")]
        public SourceIPVpcInfo[] VpcInfo{ get; set; }

        /// <summary>
        /// List of call request clients
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqClient")]
        public string[] ReqClient{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CallID", this.CallID);
            this.SetParamSimple(map, prefix + "AccessKey", this.AccessKey);
            this.SetParamSimple(map, prefix + "AccessKeyRemark", this.AccessKeyRemark);
            this.SetParamSimple(map, prefix + "AccessKeyID", this.AccessKeyID);
            this.SetParamSimple(map, prefix + "SourceIP", this.SourceIP);
            this.SetParamSimple(map, prefix + "SourceIPRemark", this.SourceIPRemark);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "IPType", this.IPType);
            this.SetParamSimple(map, prefix + "EventName", this.EventName);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamArraySimple(map, prefix + "PolicySet.", this.PolicySet);
            this.SetParamSimple(map, prefix + "CallCount", this.CallCount);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "FirstCallTime", this.FirstCallTime);
            this.SetParamSimple(map, prefix + "LastCallTime", this.LastCallTime);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "ShowStatus", this.ShowStatus);
            this.SetParamSimple(map, prefix + "ISP", this.ISP);
            this.SetParamArrayObj(map, prefix + "VpcInfo.", this.VpcInfo);
            this.SetParamArraySimple(map, prefix + "ReqClient.", this.ReqClient);
        }
    }
}

