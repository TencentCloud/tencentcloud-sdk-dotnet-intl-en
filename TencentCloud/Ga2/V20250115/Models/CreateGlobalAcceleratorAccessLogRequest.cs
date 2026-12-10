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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class CreateGlobalAcceleratorAccessLogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique Id of the sample GA</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorId")]
        public string GlobalAcceleratorId{ get; set; }

        /// <summary>
        /// <p>Listener Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// <p>Terminal node group Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointGroupId")]
        public string EndpointGroupId{ get; set; }

        /// <summary>
        /// <p>Logset region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudRegion")]
        public string CloudRegion{ get; set; }

        /// <summary>
        /// <p>Log topic Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudLogId")]
        public string CloudLogId{ get; set; }

        /// <summary>
        /// <p>Log Set Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudLogSetId")]
        public string CloudLogSetId{ get; set; }

        /// <summary>
        /// <p>Specify data collection fields</p><p>Enumeration values:</p><ul><li>session_time: Layer 4, session duration</li><li>upstream_bytes_received: Layer 4 and Layer 7, number of bytes received from the terminal node</li><li>upstream_bytes_sent: Layer 4 and Layer 7, number of bytes sent to the terminal node</li><li>request_method: Layer 7, GET/POST</li><li>scheme: Layer 7, http/https</li><li>request_uri: Layer 7, uri of the client's raw request</li><li>uri: Layer 7, uri of the current request</li><li>host: Layer 7, domain name accessed by the client (Layer 7)</li><li>remote_user: Layer 7, userName for basic authentication ("-" when unauthenticated)</li><li>http_user_agent: Layer 7, client browser identification</li><li>http_referer: Layer 7, request source URL ("-" when accessed directly from the address bar)</li><li>http_x_forwarded_for: Layer 7, records the client's original IP and the proxy server IP chain it transited</li><li>content_type: Layer 7, content_type</li><li>body_bytes_sent: Layer 7, http body size sent to the client, excluding the header</li><li>request_time: Layer 7, total time from receiving the first byte of the client request to sending the last byte of the response (unit: seconds)</li><li>sent_http_content_type: Layer 7, response content type</li><li>upstream_header_time: Layer 7, arrival time of the terminal node's response header</li><li>upstream_response_length: Layer 7, length of the response body returned by the terminal node</li><li>upstream_response_time: Layer 7, complete response time of the terminal node</li><li>upstream_status: Layer 7, http status code returned by the terminal node</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldKeys")]
        public string[] FieldKeys{ get; set; }

        /// <summary>
        /// <p>Log description</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowLogDescription")]
        public string FlowLogDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GlobalAcceleratorId", this.GlobalAcceleratorId);
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "EndpointGroupId", this.EndpointGroupId);
            this.SetParamSimple(map, prefix + "CloudRegion", this.CloudRegion);
            this.SetParamSimple(map, prefix + "CloudLogId", this.CloudLogId);
            this.SetParamSimple(map, prefix + "CloudLogSetId", this.CloudLogSetId);
            this.SetParamArraySimple(map, prefix + "FieldKeys.", this.FieldKeys);
            this.SetParamSimple(map, prefix + "FlowLogDescription", this.FlowLogDescription);
        }
    }
}

