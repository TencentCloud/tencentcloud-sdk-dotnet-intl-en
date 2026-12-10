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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class Config : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Message retention period in milliseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Retention")]
        public long? Retention{ get; set; }

        /// <summary>
        /// Minimum number of sync replications
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinInsyncReplicas")]
        public long? MinInsyncReplicas{ get; set; }

        /// <summary>
        /// Log cleanup mode. Default value: delete.
        /// delete: logs will be deleted by save time; compact: logs will be compressed by key; compact, delete: logs will be compressed by key and deleted by save time.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CleanUpPolicy")]
        public string CleanUpPolicy{ get; set; }

        /// <summary>
        /// Duration of Segment shard scrolling in milliseconds.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentMs")]
        public long? SegmentMs{ get; set; }

        /// <summary>
        /// 0: false, 1: true.
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UncleanLeaderElectionEnable")]
        public long? UncleanLeaderElectionEnable{ get; set; }

        /// <summary>
        /// Segment specifies the number of bytes for sharding scroll. unit: bytes.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentBytes")]
        public long? SegmentBytes{ get; set; }

        /// <summary>
        /// Maximum message byte size. unit: bytes.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxMessageBytes")]
        public long? MaxMessageBytes{ get; set; }

        /// <summary>
        /// Specifies the message retention file size in Bytes.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionBytes")]
        public long? RetentionBytes{ get; set; }

        /// <summary>
        /// The time type for message saving. CreateTime means the time when the producer created this message. LogAppendTime means the time when the broker received the message.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogMsgTimestampType")]
        public string LogMsgTimestampType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Retention", this.Retention);
            this.SetParamSimple(map, prefix + "MinInsyncReplicas", this.MinInsyncReplicas);
            this.SetParamSimple(map, prefix + "CleanUpPolicy", this.CleanUpPolicy);
            this.SetParamSimple(map, prefix + "SegmentMs", this.SegmentMs);
            this.SetParamSimple(map, prefix + "UncleanLeaderElectionEnable", this.UncleanLeaderElectionEnable);
            this.SetParamSimple(map, prefix + "SegmentBytes", this.SegmentBytes);
            this.SetParamSimple(map, prefix + "MaxMessageBytes", this.MaxMessageBytes);
            this.SetParamSimple(map, prefix + "RetentionBytes", this.RetentionBytes);
            this.SetParamSimple(map, prefix + "LogMsgTimestampType", this.LogMsgTimestampType);
        }
    }
}

