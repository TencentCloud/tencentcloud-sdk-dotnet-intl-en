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

    public class InferenceProbe : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Probe check type.</p><p>Valid values:</p><ul><li>HTTPGet: HTTP GET check</li><li>TCPSocket: TCP socket check</li><li>GRPC: GRPC check</li></ul><p>Default value: HTTPGet</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProbeType")]
        public string ProbeType{ get; set; }

        /// <summary>
        /// <p>HTTP GET request check configuration.</p><p>Input parameter restriction: required when <code>ProbeType</code> is set to <code>HTTPGet</code>.</p><p> The probe is considered healthy when the HTTP response status code is greater than or equal to 200 and less than 400.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HTTPGet")]
        public InferenceProbeHTTPGetConfig HTTPGet{ get; set; }

        /// <summary>
        /// <p>TCP socket check configuration.</p><p>Input parameter restriction: required when <code>ProbeType</code> is set to <code>TCPSocket</code>.</p><p>The probe is considered healthy when a TCP connection is successfully established.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCPSocket")]
        public InferenceProbeTCPSocketConfig TCPSocket{ get; set; }

        /// <summary>
        /// <p>GRPC check configuration.</p><p>Input parameter restriction: required when <code>ProbeType</code> is set to <code>GRPC</code>.</p><p>Calls the gRPC health check API. The probe is considered healthy when the response <code>status</code> is <code>SERVING</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GRPC")]
        public InferenceProbeGRPCConfig GRPC{ get; set; }

        /// <summary>
        /// <p>Initial delay time.</p><p>Valid range: [0, 600]</p><p>Unit: Seconds</p><p>Default value: 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitialDelaySeconds")]
        public long? InitialDelaySeconds{ get; set; }

        /// <summary>
        /// <p>Probe interval.</p><p>Valid range: [1, 120]</p><p>Unit: Seconds</p><p>Default value: 10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodSeconds")]
        public long? PeriodSeconds{ get; set; }

        /// <summary>
        /// <p>Probe timeout.</p><p>Valid range: [1, 120]</p><p>Unit: Seconds</p><p>Default value: 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSeconds")]
        public long? TimeoutSeconds{ get; set; }

        /// <summary>
        /// <p>Probe success threshold.</p><p>Valid range: [1, 120]</p><p>Unit: Times</p><p>Default value: 1</p><p>The value is fixed at 1 for startup probes and liveness probes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessThreshold")]
        public long? SuccessThreshold{ get; set; }

        /// <summary>
        /// <p>Probe failure threshold.</p><p>Valid range: [1, 120]</p><p>Unit: Times</p><p>Default value: 3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureThreshold")]
        public long? FailureThreshold{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProbeType", this.ProbeType);
            this.SetParamObj(map, prefix + "HTTPGet.", this.HTTPGet);
            this.SetParamObj(map, prefix + "TCPSocket.", this.TCPSocket);
            this.SetParamObj(map, prefix + "GRPC.", this.GRPC);
            this.SetParamSimple(map, prefix + "InitialDelaySeconds", this.InitialDelaySeconds);
            this.SetParamSimple(map, prefix + "PeriodSeconds", this.PeriodSeconds);
            this.SetParamSimple(map, prefix + "TimeoutSeconds", this.TimeoutSeconds);
            this.SetParamSimple(map, prefix + "SuccessThreshold", this.SuccessThreshold);
            this.SetParamSimple(map, prefix + "FailureThreshold", this.FailureThreshold);
        }
    }
}

