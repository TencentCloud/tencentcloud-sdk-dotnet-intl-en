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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ClassicalListener : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CLB listener ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// <p>CLB listener port</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerPort")]
        public long? ListenerPort{ get; set; }

        /// <summary>
        /// <p>listener backend forwarding port</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePort")]
        public long? InstancePort{ get; set; }

        /// <summary>
        /// <p>Listener name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerName")]
        public string ListenerName{ get; set; }

        /// <summary>
        /// <p>Listener protocol type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>Session persistence time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionExpire")]
        public long? SessionExpire{ get; set; }

        /// <summary>
        /// <p>Whether health check is enabled: 1 (enabled), 0 (disabled)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthSwitch")]
        public long? HealthSwitch{ get; set; }

        /// <summary>
        /// <p>Response timeout</p><p>Unit: second</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOut")]
        public long? TimeOut{ get; set; }

        /// <summary>
        /// <p>Check interval</p><p>Unit: seconds</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalTime")]
        public long? IntervalTime{ get; set; }

        /// <summary>
        /// <p>Health threshold</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthNum")]
        public long? HealthNum{ get; set; }

        /// <summary>
        /// <p>Unhealthy threshold</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnhealthNum")]
        public long? UnhealthNum{ get; set; }

        /// <summary>
        /// <p>Request balancing method for listeners of the classic public network CLB. An empty string or wrr indicates weighted round robin. ip_hash indicates consistent hashing based on the accessed source IP address. least_conn indicates least connections.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpHash")]
        public string HttpHash{ get; set; }

        /// <summary>
        /// <p>Health check return code of HTTP and HTTPS listeners for public network CLB. For details, see the explanation of this field in listener creation API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpCode")]
        public long? HttpCode{ get; set; }

        /// <summary>
        /// <p>Health check path of HTTP and HTTPS listeners for public network CLB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpCheckPath")]
        public string HttpCheckPath{ get; set; }

        /// <summary>
        /// <p>Authentication method of the HTTPS listener for public network CLB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLMode")]
        public string SSLMode{ get; set; }

        /// <summary>
        /// <p>Server certificate ID of the HTTPS listener for the public network CLB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>Client certificate ID of the HTTPS listener for public network CLB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertCaId")]
        public string CertCaId{ get; set; }

        /// <summary>
        /// <p>Listener status. 0 indicates creating in progress, 1 indicates running.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "ListenerPort", this.ListenerPort);
            this.SetParamSimple(map, prefix + "InstancePort", this.InstancePort);
            this.SetParamSimple(map, prefix + "ListenerName", this.ListenerName);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "SessionExpire", this.SessionExpire);
            this.SetParamSimple(map, prefix + "HealthSwitch", this.HealthSwitch);
            this.SetParamSimple(map, prefix + "TimeOut", this.TimeOut);
            this.SetParamSimple(map, prefix + "IntervalTime", this.IntervalTime);
            this.SetParamSimple(map, prefix + "HealthNum", this.HealthNum);
            this.SetParamSimple(map, prefix + "UnhealthNum", this.UnhealthNum);
            this.SetParamSimple(map, prefix + "HttpHash", this.HttpHash);
            this.SetParamSimple(map, prefix + "HttpCode", this.HttpCode);
            this.SetParamSimple(map, prefix + "HttpCheckPath", this.HttpCheckPath);
            this.SetParamSimple(map, prefix + "SSLMode", this.SSLMode);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "CertCaId", this.CertCaId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

