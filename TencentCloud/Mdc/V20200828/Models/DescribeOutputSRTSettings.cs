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

namespace TencentCloud.Mdc.V20200828.Models
{
    using System.Collections.Generic;

    public class DescribeOutputSRTSettings : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Destination address list. Used when the SRT mode is CALLER.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Destinations")]
        public SRTAddressDestination[] Destinations{ get; set; }

        /// <summary>
        /// Stream Id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamId")]
        public string StreamId{ get; set; }

        /// <summary>
        /// Delay.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Latency")]
        public long? Latency{ get; set; }

        /// <summary>
        /// Receive delay.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecvLatency")]
        public long? RecvLatency{ get; set; }

        /// <summary>
        /// Peer delay.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerLatency")]
        public long? PeerLatency{ get; set; }

        /// <summary>
        /// Idle timeout period of the peer.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerIdleTimeout")]
        public long? PeerIdleTimeout{ get; set; }

        /// <summary>
        /// Encryption key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Passphrase")]
        public string Passphrase{ get; set; }

        /// <summary>
        /// Encryption key length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PbKeyLen")]
        public long? PbKeyLen{ get; set; }

        /// <summary>
        /// SRT mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// Server listening address, used when the SRT mode is LISTENER.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceAddresses")]
        public OutputSRTSourceAddressResp[] SourceAddresses{ get; set; }

        /// <summary>
        /// SRT FEC configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FEC")]
        public SRTFECFullOptions FEC{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Destinations.", this.Destinations);
            this.SetParamSimple(map, prefix + "StreamId", this.StreamId);
            this.SetParamSimple(map, prefix + "Latency", this.Latency);
            this.SetParamSimple(map, prefix + "RecvLatency", this.RecvLatency);
            this.SetParamSimple(map, prefix + "PeerLatency", this.PeerLatency);
            this.SetParamSimple(map, prefix + "PeerIdleTimeout", this.PeerIdleTimeout);
            this.SetParamSimple(map, prefix + "Passphrase", this.Passphrase);
            this.SetParamSimple(map, prefix + "PbKeyLen", this.PbKeyLen);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArrayObj(map, prefix + "SourceAddresses.", this.SourceAddresses);
            this.SetParamObj(map, prefix + "FEC.", this.FEC);
        }
    }
}

