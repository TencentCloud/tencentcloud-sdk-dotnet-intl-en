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

namespace TencentCloud.Trabbit.V20230418.Models
{
    using System.Collections.Generic;

    public class RabbitMQConnection : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Connection name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionName")]
        public string ConnectionName{ get; set; }

        /// <summary>
        /// Client IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerHost")]
        public string PeerHost{ get; set; }

        /// <summary>
        /// Specifies the connection status, including starting, tuning, opening, running, flow, blocking, blocked, closing, and closed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// User that who has created this connection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// Whether ssl is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSL")]
        public bool? SSL{ get; set; }

        /// <summary>
        /// Connection protocol.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Specifies the number of channels under the connection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channels")]
        public long? Channels{ get; set; }

        /// <summary>
        /// Inbound traffic volume in bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncomingBytes")]
        public float? IncomingBytes{ get; set; }

        /// <summary>
        /// Outbound traffic volume in bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutgoingBytes")]
        public float? OutgoingBytes{ get; set; }

        /// <summary>
        /// Heartbeat interval. Default 60s.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Heartbeat")]
        public ulong? Heartbeat{ get; set; }

        /// <summary>
        /// Maximum number of channels per link. Default 1024.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxChannel")]
        public ulong? MaxChannel{ get; set; }

        /// <summary>
        /// Idle time point
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleSince")]
        public string IdleSince{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConnectionName", this.ConnectionName);
            this.SetParamSimple(map, prefix + "PeerHost", this.PeerHost);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "SSL", this.SSL);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Channels", this.Channels);
            this.SetParamSimple(map, prefix + "IncomingBytes", this.IncomingBytes);
            this.SetParamSimple(map, prefix + "OutgoingBytes", this.OutgoingBytes);
            this.SetParamSimple(map, prefix + "Heartbeat", this.Heartbeat);
            this.SetParamSimple(map, prefix + "MaxChannel", this.MaxChannel);
            this.SetParamSimple(map, prefix + "IdleSince", this.IdleSince);
        }
    }
}

