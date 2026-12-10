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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class ModifyApplicationProxyRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Site ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Proxy ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyId")]
        public string ProxyId{ get; set; }

        /// <summary>
        /// Rule ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// Origin server type. Valid values:
        /// <li>`custom`: Manually added;</li>
        /// <li>origins: origin server group.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginType")]
        public string OriginType{ get; set; }

        /// <summary>
        /// Port. Supported formats:
        /// <li>80: port 80;</li>
        /// <li>81-90: ports 81 to 90.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string[] Port{ get; set; }

        /// <summary>
        /// Protocol. Valid values:
        /// <li>TCP: TCP protocol;</li>
        /// <li>UDP: UDP protocol.</li>Leave it blank to keep the original value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proto")]
        public string Proto{ get; set; }

        /// <summary>
        /// Details of the origin server:
        /// <li>When OriginType is custom, it indicates one or more origin servers, such as `["8.8.8.8","9.9.9.9"]` or `OriginValue=["test.com"]`;</li>
        /// <li>When OriginType is origins, it requires one and only one element, indicating the origin server group ID, such as ["origin-537f5b41-162a-11ed-abaa-525400c5da15"].</li>
        /// 
        /// If not specified, the original value is retained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginValue")]
        public string[] OriginValue{ get; set; }

        /// <summary>
        /// Pass the client IP address. Valid values:
        /// <li>TOA: TOA (selectable only when Proto = TCP);</li>
        /// <li>PPV1: passing via Proxy Protocol V1, available only when Proto = TCP;</li>
        /// <li>PPV2: passing via Proxy Protocol V2;</li>
        /// <li>OFF: no passing.</li>Leave it blank to keep the original value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardClientIp")]
        public string ForwardClientIp{ get; set; }

        /// <summary>
        /// Whether to enable session persistence. Valid values:
        /// <li>true: Enable;</li>
        /// <li>false: Disable.</li>If not specified, false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionPersist")]
        public bool? SessionPersist{ get; set; }

        /// <summary>
        /// Duration for session persistence, in seconds. The value takes effect only when SessionPersist is true.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionPersistTime")]
        public ulong? SessionPersistTime{ get; set; }

        /// <summary>
        /// Origin server port. Supported formats:
        /// <li>Single port: 80;</li>
        /// <li>Port range: 81-90, ports 81 to 90.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPort")]
        public string OriginPort{ get; set; }

        /// <summary>
        /// Rule tag. If not specified, the original value is retained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTag")]
        public string RuleTag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ProxyId", this.ProxyId);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "OriginType", this.OriginType);
            this.SetParamArraySimple(map, prefix + "Port.", this.Port);
            this.SetParamSimple(map, prefix + "Proto", this.Proto);
            this.SetParamArraySimple(map, prefix + "OriginValue.", this.OriginValue);
            this.SetParamSimple(map, prefix + "ForwardClientIp", this.ForwardClientIp);
            this.SetParamSimple(map, prefix + "SessionPersist", this.SessionPersist);
            this.SetParamSimple(map, prefix + "SessionPersistTime", this.SessionPersistTime);
            this.SetParamSimple(map, prefix + "OriginPort", this.OriginPort);
            this.SetParamSimple(map, prefix + "RuleTag", this.RuleTag);
        }
    }
}

