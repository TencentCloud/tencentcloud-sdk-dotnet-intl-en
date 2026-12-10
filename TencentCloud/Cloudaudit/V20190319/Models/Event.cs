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

namespace TencentCloud.Cloudaudit.V20190319.Models
{
    using System.Collections.Generic;

    public class Event : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Log ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public string EventId{ get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Event Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTime")]
        public string EventTime{ get; set; }

        /// <summary>
        /// Log details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAuditEvent")]
        public string CloudAuditEvent{ get; set; }

        /// <summary>
        /// Description of resource type in Chinese (please use this field as required; if you are using other languages, ignore this field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTypeCn")]
        public string ResourceTypeCn{ get; set; }

        /// <summary>
        /// Authentication error code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public long? ErrorCode{ get; set; }

        /// <summary>
        /// Event name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventName")]
        public string EventName{ get; set; }

        /// <summary>
        /// Certificate ID
        /// Note: `null` may be returned for this field, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretId")]
        public string SecretId{ get; set; }

        /// <summary>
        /// Request source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventSource")]
        public string EventSource{ get; set; }

        /// <summary>
        /// Request ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestID")]
        public string RequestID{ get; set; }

        /// <summary>
        /// Resource region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// Root account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountID")]
        public long? AccountID{ get; set; }

        /// <summary>
        /// Source IP
        /// Note: `null` may be returned for this field, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPAddress")]
        public string SourceIPAddress{ get; set; }

        /// <summary>
        /// Description of event name in Chinese (please use this field as required; if you are using other languages, ignore this field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventNameCn")]
        public string EventNameCn{ get; set; }

        /// <summary>
        /// Resource pair
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public Resource Resources{ get; set; }

        /// <summary>
        /// Event region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventRegion")]
        public string EventRegion{ get; set; }

        /// <summary>
        /// IP location
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "EventTime", this.EventTime);
            this.SetParamSimple(map, prefix + "CloudAuditEvent", this.CloudAuditEvent);
            this.SetParamSimple(map, prefix + "ResourceTypeCn", this.ResourceTypeCn);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "EventName", this.EventName);
            this.SetParamSimple(map, prefix + "SecretId", this.SecretId);
            this.SetParamSimple(map, prefix + "EventSource", this.EventSource);
            this.SetParamSimple(map, prefix + "RequestID", this.RequestID);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "AccountID", this.AccountID);
            this.SetParamSimple(map, prefix + "SourceIPAddress", this.SourceIPAddress);
            this.SetParamSimple(map, prefix + "EventNameCn", this.EventNameCn);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "EventRegion", this.EventRegion);
            this.SetParamSimple(map, prefix + "Location", this.Location);
        }
    }
}

